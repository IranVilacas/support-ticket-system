using Microsoft.EntityFrameworkCore;
using SupportTicket.Api.Data;
using SupportTicket.Api.Dtos;
using SupportTicket.Api.Models;
using SupportTicket.Api.Services;
using Xunit;

namespace SupportTicket.Tests;

public class TicketServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly TicketService _service;

    public TicketServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();
        _service = new TicketService(_db);
    }

    public void Dispose() => _db.Dispose();

    private static TicketRequest SampleRequest(string title = "Computador não liga") => new(
        Title: title,
        Description: "O computador do caixa não liga após queda de energia.",
        Requester: "Loja 1",
        Category: TicketCategory.Hardware,
        Priority: TicketPriority.Alta,
        Assignee: null);

    [Fact]
    public async Task Create_StartsAsAberto()
    {
        var created = await _service.CreateAsync(SampleRequest());
        Assert.Equal(TicketStatus.Aberto, created.Status);
        Assert.Equal(TicketPriority.Alta, created.Priority);
        Assert.Equal(0, created.CommentsCount);
    }

    [Theory]
    [InlineData(TicketStatus.Aberto, TicketStatus.EmAndamento, true)]
    [InlineData(TicketStatus.EmAndamento, TicketStatus.Resolvido, true)]
    [InlineData(TicketStatus.Resolvido, TicketStatus.Fechado, true)]
    [InlineData(TicketStatus.Fechado, TicketStatus.Aberto, true)]       // reabertura
    [InlineData(TicketStatus.Fechado, TicketStatus.EmAndamento, false)] // precisa reabrir antes
    [InlineData(TicketStatus.Resolvido, TicketStatus.Aberto, false)]
    public void StatusTransitions_FollowRules(TicketStatus from, TicketStatus to, bool allowed)
        => Assert.Equal(allowed, TicketService.IsTransitionAllowed(from, to));

    [Fact]
    public async Task ChangeStatus_InvalidTransition_Throws()
    {
        var created = await _service.CreateAsync(SampleRequest());
        await _service.ChangeStatusAsync(created.Id, TicketStatus.Resolvido);
        await _service.ChangeStatusAsync(created.Id, TicketStatus.Fechado);
        await Assert.ThrowsAsync<InvalidStatusTransitionException>(
            () => _service.ChangeStatusAsync(created.Id, TicketStatus.EmAndamento));
    }

    [Fact]
    public async Task FullFlow_CreateCommentResolveClose()
    {
        var created = await _service.CreateAsync(SampleRequest());
        var comment = await _service.AddCommentAsync(created.Id, "Técnico Demo", "Fonte queimada, trocando a peça.");
        Assert.Equal("Técnico Demo", comment.Author);

        await _service.ChangeStatusAsync(created.Id, TicketStatus.EmAndamento);
        await _service.ChangeStatusAsync(created.Id, TicketStatus.Resolvido);
        var closed = await _service.ChangeStatusAsync(created.Id, TicketStatus.Fechado);

        Assert.Equal(TicketStatus.Fechado, closed.Status);
        var detail = await _service.GetAsync(created.Id);
        Assert.Single(detail.Comments!);
    }

    [Fact]
    public async Task List_FiltersByStatusPriorityAndSearch()
    {
        await _service.CreateAsync(SampleRequest("Impressora sem papel"));
        var second = await _service.CreateAsync(SampleRequest("Rede lenta na loja"));
        await _service.ChangeStatusAsync(second.Id, TicketStatus.EmAndamento);

        var open = await _service.ListAsync(TicketStatus.Aberto, null, null);
        Assert.Single(open);
        Assert.Equal("Impressora sem papel", open[0].Title);

        var search = await _service.ListAsync(null, TicketPriority.Alta, "rede");
        Assert.Single(search);
        Assert.Equal(second.Id, search[0].Id);
    }

    [Fact]
    public async Task Dashboard_CountsByStatusAndPriority()
    {
        await _service.CreateAsync(SampleRequest("Chamado 1"));
        var second = await _service.CreateAsync(SampleRequest("Chamado 2"));
        await _service.ChangeStatusAsync(second.Id, TicketStatus.Resolvido);

        var dashboard = await _service.DashboardAsync();
        Assert.Equal(2, dashboard.Total);
        Assert.Equal(1, dashboard.Open);
        Assert.Equal(1, dashboard.ByStatus[nameof(TicketStatus.Aberto)]);
        Assert.Equal(1, dashboard.ByStatus[nameof(TicketStatus.Resolvido)]);
        Assert.Equal(2, dashboard.ByPriority[nameof(TicketPriority.Alta)]);
    }

    [Fact]
    public async Task Get_MissingTicket_ThrowsNotFound()
        => await Assert.ThrowsAsync<TicketNotFoundException>(() => _service.GetAsync(9999));

    [Fact]
    public void PasswordHasher_VerifiesOnlyCorrectPassword()
    {
        var hash = PasswordHasher.Hash("Demo@123");
        Assert.True(PasswordHasher.Verify("Demo@123", hash));
        Assert.False(PasswordHasher.Verify("senha-errada", hash));
    }
}
