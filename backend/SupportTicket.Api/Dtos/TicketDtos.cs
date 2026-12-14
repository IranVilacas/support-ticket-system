using System.ComponentModel.DataAnnotations;
using SupportTicket.Api.Models;

namespace SupportTicket.Api.Dtos;

public record TicketRequest(
    [Required(ErrorMessage = "Informe o título do chamado.")]
    [StringLength(160, MinimumLength = 3, ErrorMessage = "O título deve ter entre 3 e 160 caracteres.")]
    string Title,

    [Required(ErrorMessage = "Descreva o problema.")]
    [StringLength(4000, MinimumLength = 10, ErrorMessage = "A descrição deve ter pelo menos 10 caracteres.")]
    string Description,

    [Required(ErrorMessage = "Informe quem solicitou o chamado.")]
    [StringLength(120, ErrorMessage = "O solicitante deve ter no máximo 120 caracteres.")]
    string Requester,

    TicketCategory Category,
    TicketPriority Priority,

    [StringLength(120, ErrorMessage = "O responsável deve ter no máximo 120 caracteres.")]
    string? Assignee);

public record TicketStatusRequest(TicketStatus Status);

public record CommentRequest(
    [Required(ErrorMessage = "Escreva o comentário.")]
    [StringLength(2000, MinimumLength = 2, ErrorMessage = "O comentário deve ter entre 2 e 2000 caracteres.")]
    string Message);

public record CommentResponse(int Id, string Author, string Message, DateTime CreatedAt);

public record TicketResponse(
    int Id,
    string Title,
    string Description,
    string Requester,
    TicketCategory Category,
    TicketPriority Priority,
    TicketStatus Status,
    string? Assignee,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    int CommentsCount,
    List<CommentResponse>? Comments)
{
    public static TicketResponse From(Ticket ticket, bool includeComments = false) => new(
        ticket.Id,
        ticket.Title,
        ticket.Description,
        ticket.Requester,
        ticket.Category,
        ticket.Priority,
        ticket.Status,
        ticket.Assignee,
        ticket.CreatedAt,
        ticket.UpdatedAt,
        ticket.Comments.Count,
        includeComments
            ? ticket.Comments
                .OrderBy(c => c.CreatedAt)
                .Select(c => new CommentResponse(c.Id, c.Author, c.Message, c.CreatedAt))
                .ToList()
            : null);
}

public record DashboardResponse(
    int Total,
    int Open,
    Dictionary<string, int> ByStatus,
    Dictionary<string, int> ByPriority);
