using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportTicket.Api.Dtos;
using SupportTicket.Api.Services;

namespace SupportTicket.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly TicketService _tickets;

    public DashboardController(TicketService tickets) => _tickets = tickets;

    [HttpGet]
    public async Task<ActionResult<DashboardResponse>> Get()
        => Ok(await _tickets.DashboardAsync());
}

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "UP" });
}
