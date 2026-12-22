using Microsoft.AspNetCore.Mvc;
using TicketService.Api.Application.DTOs;
using TicketService.Api.Application.Interfaces;

namespace TicketService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAdminAuthService _authService;

    public AuthController(IAdminAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AdminLoginRequest request, CancellationToken ct)
    {
        var result = await _authService.LoginAsync(request, ct);
        return result is null
            ? Unauthorized(new { message = "Неверный логин или пароль" })
            : Ok(result);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromHeader(Name = "X-Admin-Token")] string? token)
    {
        await _authService.LogoutAsync(token);
        return NoContent();
    }
}