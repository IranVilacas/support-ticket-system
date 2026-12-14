namespace SupportTicket.Api.Models;

public class Ticket
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Requester { get; set; } = string.Empty;
    public TicketCategory Category { get; set; } = TicketCategory.Outro;
    public TicketPriority Priority { get; set; } = TicketPriority.Media;
    public TicketStatus Status { get; set; } = TicketStatus.Aberto;
    public string? Assignee { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public List<TicketComment> Comments { get; set; } = new();
}
