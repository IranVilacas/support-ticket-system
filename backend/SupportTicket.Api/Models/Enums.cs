namespace SupportTicket.Api.Models;

public enum TicketStatus
{
    Aberto,
    EmAndamento,
    AguardandoSolicitante,
    Resolvido,
    Fechado
}

public enum TicketPriority
{
    Baixa,
    Media,
    Alta,
    Critica
}

public enum TicketCategory
{
    Hardware,
    Software,
    Rede,
    Acesso,
    Impressora,
    Outro
}
