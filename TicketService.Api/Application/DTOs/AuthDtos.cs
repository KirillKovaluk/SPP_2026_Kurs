namespace TicketService.Api.Application.DTOs;

public record AdminLoginRequest(string Username, string Password);
public record AdminLoginResponse(string Token, string Username, int ExpiresInMinutes);