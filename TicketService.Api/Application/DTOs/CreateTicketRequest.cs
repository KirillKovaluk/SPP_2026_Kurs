using TicketService.Api.Domain.Entities;
using TicketService.Api.Domain.Enums;

namespace TicketService.Api.Application.DTOs;

public record CreateTicketRequest(
    string Title,
    string Description,
    TicketPriority Priority,
    string Category,
    UserInfo Author,
    List<string>? Tags
);
