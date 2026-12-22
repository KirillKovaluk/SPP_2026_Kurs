using Microsoft.AspNetCore.Mvc;
using TicketService.Api.Application.DTOs;
using TicketService.Api.Application.Interfaces;

namespace TicketService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly IAdminAuthService _authService;

    public TicketsController(ITicketService ticketService, IAdminAuthService authService)
    {
        _ticketService = ticketService;
        _authService = authService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var (items, _) = await _ticketService.GetTicketsAsync(ct);
        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id, CancellationToken ct)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id, ct);
        return ticket is null ? NotFound(new { message = "Заявка не найдена" }) : Ok(ticket);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTicketRequest request, CancellationToken ct)
    {
        var created = await _ticketService.CreateTicketAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> ChangeStatus(string id, [FromBody] ChangeStatusRequest request, CancellationToken ct)
    {
        try
        {
            var updated = await _ticketService.ChangeStatusAsync(id, request, ct);
            return updated is null ? NotFound(new { message = "Заявка не найдена" }) : Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/comments")]
    public async Task<IActionResult> AddComment(
        string id,
        [FromBody] AddCommentRequest request,
        [FromHeader(Name = "X-Admin-Token")] string? token,
        CancellationToken ct)
    {
        var adminName = await _authService.ValidateTokenAsync(token, ct);
        if (adminName is null)
            return Unauthorized(new { message = "Требуется авторизация администратора" });

        var updated = await _ticketService.AddCommentAsync(id, new AddCommentRequest(adminName, request.Text), ct);
        return updated is null ? NotFound(new { message = "Заявка не найдена" }) : Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        var deleted = await _ticketService.DeleteTicketAsync(id, ct);
        return deleted ? NoContent() : NotFound(new { message = "Заявка не найдена" });
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats(CancellationToken ct)
    {
        var (stats, _) = await _ticketService.GetStatsAsync(ct);
        return Ok(stats);
    }
}