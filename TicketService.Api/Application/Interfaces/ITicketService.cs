using System.Net.Sockets;
using TicketService.Api.Application.DTOs;
using TicketService.Api.Domain.Entities;

namespace TicketService.Api.Application.Interfaces;

public interface ITicketService
{
    Task<(List<Ticket> Items, bool FromCache)> GetTicketsAsync(CancellationToken ct = default);
    Task<Ticket?> GetTicketByIdAsync(string id, CancellationToken ct = default);
    Task<Ticket> CreateTicketAsync(CreateTicketRequest request, CancellationToken ct = default);
    Task<Ticket?> ChangeStatusAsync(string id, ChangeStatusRequest request, CancellationToken ct = default);
    Task<Ticket?> AddCommentAsync(string id, AddCommentRequest request, CancellationToken ct = default);
    Task<bool> DeleteTicketAsync(string id, CancellationToken ct = default);
    Task<(TicketStatsResponse Stats, bool FromCache)> GetStatsAsync(CancellationToken ct = default);
}
