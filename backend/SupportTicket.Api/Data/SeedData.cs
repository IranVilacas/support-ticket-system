using Microsoft.EntityFrameworkCore;
using SupportTicket.Api.Models;
using SupportTicket.Api.Services;

namespace SupportTicket.Api.Data;

/// <summary>
/// Dados iniciais apenas para desenvolvimento/demonstração.
/// O usuário demo NÃO deve ser usado em produção.
/// </summary>
public static class SeedData
{
    public const string DemoEmail = "admin@demo.local";
    public const string DemoPassword = "Demo@123";

    public static async Task InitializeAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (!await db.Users.AnyAsync(u => u.Email == DemoEmail))
        {
            db.Users.Add(new User
            {
                Name = "Técnico Demo",
                Email = DemoEmail,
                PasswordHash = PasswordHasher.Hash(DemoPassword),
                Role = "Tecnico"
            });
            await db.SaveChangesAsync();
        }

        if (!await db.Tickets.AnyAsync())
        {
            var now = DateTime.UtcNow;
            db.Tickets.AddRange(
                new Ticket
                {
                    Title = "Impressora do setor financeiro não imprime",
                    Description = "A impressora compartilhada parou de responder após a troca do roteador. Fila de impressão acumula documentos.",
                    Requester = "Maria Souza (Financeiro)",
                    Category = TicketCategory.Impressora,
                    Priority = TicketPriority.Alta,
                    Status = TicketStatus.EmAndamento,
                    Assignee = "Técnico Demo",
                    CreatedAt = now.AddHours(-5),
                    UpdatedAt = now.AddHours(-1),
                    Comments = new List<TicketComment>
                    {
                        new() { Author = "Técnico Demo", Message = "Verifiquei o IP da impressora: mudou após a troca do roteador. Atualizando a porta nos computadores do setor.", CreatedAt = now.AddHours(-1) }
                    }
                },
                new Ticket
                {
                    Title = "Usuário novo precisa de acesso ao sistema de vendas",
                    Description = "Colaborador admitido hoje precisa de login, e-mail corporativo e permissão de consulta no sistema de vendas.",
                    Requester = "RH",
                    Category = TicketCategory.Acesso,
                    Priority = TicketPriority.Media,
                    Status = TicketStatus.Aberto,
                    CreatedAt = now.AddHours(-2),
                    UpdatedAt = now.AddHours(-2)
                },
                new Ticket
                {
                    Title = "Internet lenta na loja 2 no horário de pico",
                    Description = "Entre 11h e 13h o sistema de caixa fica lento e às vezes desconecta. Suspeita de saturação do link.",
                    Requester = "Gerente Loja 2",
                    Category = TicketCategory.Rede,
                    Priority = TicketPriority.Critica,
                    Status = TicketStatus.Aberto,
                    CreatedAt = now.AddMinutes(-40),
                    UpdatedAt = now.AddMinutes(-40)
                },
                new Ticket
                {
                    Title = "Troca de mouse com defeito",
                    Description = "Mouse do caixa 3 falhando no clique. Substituído por um novo do estoque.",
                    Requester = "Operador Caixa 3",
                    Category = TicketCategory.Hardware,
                    Priority = TicketPriority.Baixa,
                    Status = TicketStatus.Resolvido,
                    Assignee = "Técnico Demo",
                    CreatedAt = now.AddDays(-1),
                    UpdatedAt = now.AddHours(-20)
                });
            await db.SaveChangesAsync();
        }
    }
}
