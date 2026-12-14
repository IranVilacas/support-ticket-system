using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportTicket.Api.Dtos;
using SupportTicket.Api.Models;
using SupportTicket.Api.Services;

namespace SupportTicket.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly TicketService _tickets;

    public TicketsController(TicketService tickets) => _tickets = tickets;

    [HttpGet]
    public async Task<ActionResult<List<TicketResponse>>> List(
        [FromQuery] TicketStatus? status,
        [FromQuery] TicketPriority? priority,
        [FromQuery] string? search)
        => Ok(await _tickets.ListAsync(status, priority, search));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketResponse>> Get(int id)
        => Ok(await _tickets.GetAsync(id));

    [HttpPost]
    public async Task<ActionResult<TicketResponse>> Create(TicketRequest request)
    {
        var created = await _tickets.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TicketResponse>> Update(int id, TicketRequest request)
        => Ok(await _tickets.UpdateAsync(id, request));

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<TicketResponse>> ChangeStatus(int id, TicketStatusRequest request)
        => Ok(await _tickets.ChangeStatusAsync(id, request.Status));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _tickets.DeleteAsync(id);
        return NoContent();
    }

    [HttpPost("{id:int}/comments")]
    public async Task<ActionResult<CommentResponse>> AddComment(int id, CommentRequest request)
    {
        var author = User.FindFirstValue(ClaimTypes.Name) ?? "Técnico";
        var comment = await _tickets.AddCommentAsync(id, author, request.Message);
        return StatusCode(StatusCodes.Status201Created, comment);
    }
}
