using TicketService.Api.Application.DTOs;

namespace TicketService.Api.Application.Interfaces;

public interface ITicketAnalyticsRepository
{
    Task<TicketStatsResponse> GetStatisticsAsync(CancellationToken ct = default);
}
