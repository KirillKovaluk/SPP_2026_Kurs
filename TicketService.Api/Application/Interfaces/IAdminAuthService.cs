using TicketService.Api.Application.DTOs;

namespace TicketService.Api.Application.Interfaces;

public interface IAdminAuthService
{
    Task<AdminLoginResponse?> LoginAsync(AdminLoginRequest request, CancellationToken ct = default);
    Task<string?> ValidateTokenAsync(string? token, CancellationToken ct = default);
    Task LogoutAsync(string? token);
}