using TicketService.Api.Domain.Entities;
using TicketService.Api.Domain.Enums;

namespace TicketService.Api.Application.DTOs;

public record ChangeStatusRequest(
    TicketStatus Status,
    string ChangedBy,
    UserInfo? Assignee = null
);
