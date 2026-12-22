using TicketService.Api.Application.DTOs;
using TicketService.Api.Application.Interfaces;

namespace TicketService.Api.Application.Services;

public class AdminAuthService : IAdminAuthService
{
    private const string AdminUser = "admin";
    private const string AdminPass = "admin123";
    private const int SessionMinutes = 30;

    private readonly ICacheService _cache;

    public AdminAuthService(ICacheService cache)
    {
        _cache = cache;
    }

    public async Task<AdminLoginResponse?> LoginAsync(AdminLoginRequest request, CancellationToken ct = default)
    {
        if (!string.Equals(request.Username, AdminUser, StringComparison.OrdinalIgnoreCase) ||
            request.Password != AdminPass)
        {
            return null;
        }

        var token = Guid.NewGuid().ToString("N");
        await _cache.SetAsync($"session:{token}", "Admin", TimeSpan.FromMinutes(SessionMinutes), ct);

        return new AdminLoginResponse(token, "Admin", SessionMinutes);
    }

    public async Task<string?> ValidateTokenAsync(string? token, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        return await _cache.GetAsync<string>($"session:{token}", ct);
    }

    public async Task LogoutAsync(string? token)
    {
        if (!string.IsNullOrWhiteSpace(token))
            await _cache.RemoveAsync($"session:{token}");
    }
}