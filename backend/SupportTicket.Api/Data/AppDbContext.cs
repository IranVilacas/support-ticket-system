using Microsoft.EntityFrameworkCore;
using SupportTicket.Api.Models;

namespace SupportTicket.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketComment> TicketComments => Set<TicketComment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Name).HasMaxLength(120);
            entity.Property(u => u.Email).HasMaxLength(180);
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.Property(t => t.Title).HasMaxLength(160);
            entity.Property(t => t.Requester).HasMaxLength(120);
            entity.Property(t => t.Assignee).HasMaxLength(120);
            // Enums gravados como texto: legível no banco e estável se a ordem mudar.
            entity.Property(t => t.Category).HasConversion<string>().HasMaxLength(40);
            entity.Property(t => t.Priority).HasConversion<string>().HasMaxLength(40);
            entity.Property(t => t.Status).HasConversion<string>().HasMaxLength(40);
            entity.HasMany(t => t.Comments)
                  .WithOne(c => c.Ticket)
                  .HasForeignKey(c => c.TicketId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TicketComment>(entity =>
        {
            entity.Property(c => c.Author).HasMaxLength(120);
        });
    }
}
