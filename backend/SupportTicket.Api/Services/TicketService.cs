using Microsoft.EntityFrameworkCore;
using SupportTicket.Api.Data;
using SupportTicket.Api.Dtos;
using SupportTicket.Api.Models;

namespace SupportTicket.Api.Services;

public class TicketNotFoundException : Exception
{
    public TicketNotFoundException(int id) : base($"Chamado {id} não encontrado.") { }
}

public class InvalidStatusTransitionException : Exception
{
    public InvalidStatusTransitionException(TicketStatus from, TicketStatus to)
        : base($"Não é possível mudar o chamado de '{from}' para '{to}'.") { }
}

public class TicketService
{
    private readonly AppDbContext _db;

    public TicketService(AppDbContext db) => _db = db;

    /// <summary>
    /// Transições de status permitidas. Um chamado fechado só pode ser
    /// reaberto (volta para Aberto); resolvido pode voltar para atendimento
    /// se o problema reaparecer.
    /// </summary>
    private static readonly Dictionary<TicketStatus, TicketStatus[]> AllowedTransitions = new()
    {
        [TicketStatus.Aberto] = new[] { TicketStatus.EmAndamento, TicketStatus.AguardandoSolicitante, TicketStatus.Resolvido, TicketStatus.Fechado },
        [TicketStatus.EmAndamento] = new[] { TicketStatus.AguardandoSolicitante, TicketStatus.Resolvido, TicketStatus.Fechado },
        [TicketStatus.AguardandoSolicitante] = new[] { TicketStatus.EmAndamento, TicketStatus.Resolvido, TicketStatus.Fechado },
        [TicketStatus.Resolvido] = new[] { TicketStatus.EmAndamento, TicketStatus.Fechado },
        [TicketStatus.Fechado] = new[] { TicketStatus.Aberto }
    };

    public static bool IsTransitionAllowed(TicketStatus from, TicketStatus to)
        => from == to || AllowedTransitions[from].Contains(to);

    public async Task<List<TicketResponse>> ListAsync(TicketStatus? status, TicketPriority? priority, string? search)
    {
        var query = _db.Tickets.Include(t => t.Comments).AsQueryable();

        if (status is not null) query = query.Where(t => t.Status == status);
        if (priority is not null) query = query.Where(t => t.Priority == priority);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(t =>
                t.Title.ToLower().Contains(term) ||
                t.Description.ToLower().Contains(term) ||
                t.Requester.ToLower().Contains(term));
        }

        var tickets = await query
            .OrderByDescending(t => t.Priority)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync();
        return tickets.Select(t => TicketResponse.From(t)).ToList();
    }

    public async Task<TicketResponse> GetAsync(int id)
    {
        var ticket = await FindAsync(id, includeComments: true);
        return TicketResponse.From(ticket, includeComments: true);
    }

    public async Task<TicketResponse> CreateAsync(TicketRequest request)
    {
        var ticket = new Ticket
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Requester = request.Requester.Trim(),
            Category = request.Category,
            Priority = request.Priority,
            Assignee = string.IsNullOrWhiteSpace(request.Assignee) ? null : request.Assignee.Trim(),
            Status = TicketStatus.Aberto,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync();
        return TicketResponse.From(ticket, includeComments: true);
    }

    public async Task<TicketResponse> UpdateAsync(int id, TicketRequest request)
    {
        var ticket = await FindAsync(id);
        ticket.Title = request.Title.Trim();
        ticket.Description = request.Description.Trim();
        ticket.Requester = request.Requester.Trim();
        ticket.Category = request.Category;
        ticket.Priority = request.Priority;
        ticket.Assignee = string.IsNullOrWhiteSpace(request.Assignee) ? null : request.Assignee.Trim();
        ticket.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return TicketResponse.From(ticket, includeComments: true);
    }

    public async Task<TicketResponse> ChangeStatusAsync(int id, TicketStatus newStatus)
    {
        var ticket = await FindAsync(id);
        if (!IsTransitionAllowed(ticket.Status, newStatus))
            throw new InvalidStatusTransitionException(ticket.Status, newStatus);
        ticket.Status = newStatus;
        ticket.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return TicketResponse.From(ticket, includeComments: true);
    }

    public async Task DeleteAsync(int id)
    {
        var ticket = await FindAsync(id);
        _db.Tickets.Remove(ticket);
        await _db.SaveChangesAsync();
    }

    public async Task<CommentResponse> AddCommentAsync(int ticketId, string author, string message)
    {
        var ticket = await FindAsync(ticketId);
        var comment = new TicketComment
        {
            TicketId = ticket.Id,
            Author = author,
            Message = message.Trim(),
            CreatedAt = DateTime.UtcNow
        };
        _db.TicketComments.Add(comment);
        ticket.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return new CommentResponse(comment.Id, comment.Author, comment.Message, comment.CreatedAt);
    }

    public async Task<DashboardResponse> DashboardAsync()
    {
        var tickets = await _db.Tickets.AsNoTracking().ToListAsync();
        var byStatus = Enum.GetValues<TicketStatus>()
            .ToDictionary(s => s.ToString(), s => tickets.Count(t => t.Status == s));
        var byPriority = Enum.GetValues<TicketPriority>()
            .ToDictionary(p => p.ToString(), p => tickets.Count(t => t.Priority == p));
        var open = tickets.Count(t => t.Status is not (TicketStatus.Resolvido or TicketStatus.Fechado));
        return new DashboardResponse(tickets.Count, open, byStatus, byPriority);
    }

    private async Task<Ticket> FindAsync(int id, bool includeComments = false)
    {
        var query = _db.Tickets.AsQueryable();
        if (includeComments) query = query.Include(t => t.Comments);
        return await query.FirstOrDefaultAsync(t => t.Id == id)
            ?? throw new TicketNotFoundException(id);
    }
}
