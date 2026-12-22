namespace TicketService.Api.Application.DTOs;

public record TicketStatsResponse(
    long TotalTickets,
    Dictionary<string, long> ByStatus,
    Dictionary<string, long> ByPriority,
    double? AverageResolutionMinutes
);
