using System.Net.Sockets;
using TicketService.Api.Domain.Entities;

namespace TicketService.Api.Application.Interfaces;

public interface ITicketRepository
{
    Task<List<Ticket>> GetAllAsync(int limit = 50, CancellationToken ct = default);
    Task<Ticket?> GetByIdAsync(string id, CancellationToken ct = default);
    Task CreateAsync(Ticket ticket, CancellationToken ct = default);
    Task<bool> UpdateAsync(Ticket ticket, CancellationToken ct = default);
    Task<bool> DeleteAsync(string id, CancellationToken ct = default);
}
