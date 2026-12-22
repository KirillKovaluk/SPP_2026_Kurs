using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using TicketService.Api.Application.DTOs;
using TicketService.Api.Application.Interfaces;
using TicketService.Api.Domain.Entities;
using TicketService.Api.Infrastructure.Settings;

namespace TicketService.Api.Infrastructure.Persistence;

public class MongoTicketRepository : ITicketRepository, ITicketAnalyticsRepository
{
    private readonly IMongoCollection<Ticket> _collection;

    public MongoTicketRepository(IMongoClient client, IOptions<MongoDbSettings> options)
    {
        var settings = options.Value;
        var database = client.GetDatabase(settings.DatabaseName);
        _collection = database.GetCollection<Ticket>(settings.CollectionName);

        CreateIndexes();
    }

    private void CreateIndexes()
    {
        var statusIndex = new CreateIndexModel<Ticket>(
            Builders<Ticket>.IndexKeys.Ascending(t => t.Status));
        var createdAtIndex = new CreateIndexModel<Ticket>(
            Builders<Ticket>.IndexKeys.Descending(t => t.CreatedAt));

        _collection.Indexes.CreateMany([statusIndex, createdAtIndex]);
    }

    public async Task<List<Ticket>> GetAllAsync(int limit = 50, CancellationToken ct = default)
    {
        return await _collection
            .Find(Builders<Ticket>.Filter.Empty)
            .SortByDescending(t => t.CreatedAt)
            .Limit(limit)
            .ToListAsync(ct);
    }

    public async Task<Ticket?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(id, out _))
            return null;

        return await _collection
            .Find(t => t.Id == id)
            .FirstOrDefaultAsync(ct);
    }

    public async Task CreateAsync(Ticket ticket, CancellationToken ct = default)
        => await _collection.InsertOneAsync(ticket, cancellationToken: ct);

    public async Task<bool> UpdateAsync(Ticket ticket, CancellationToken ct = default)
    {
        var result = await _collection.ReplaceOneAsync(
            t => t.Id == ticket.Id,
            ticket,
            cancellationToken: ct);

        return result.ModifiedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(id, out _))
            return false;

        var result = await _collection.DeleteOneAsync(t => t.Id == id, ct);
        return result.DeletedCount > 0;
    }

    public async Task<TicketStatsResponse> GetStatisticsAsync(CancellationToken ct = default)
    {
        var total = await _collection.CountDocumentsAsync(Builders<Ticket>.Filter.Empty, cancellationToken: ct);

        var statusAggregation = await _collection.Aggregate()
            .Group(t => t.Status, g => new { Status = g.Key.ToString(), Count = g.LongCount() })
            .ToListAsync(ct);

        var priorityAggregation = await _collection.Aggregate()
            .Group(t => t.Priority, g => new { Priority = g.Key.ToString(), Count = g.LongCount() })
            .ToListAsync(ct);

        var resolvedTickets = await _collection
            .Find(t => t.ResolvedAt != null)
            .Project(t => new { t.CreatedAt, t.ResolvedAt })
            .ToListAsync(ct);

        double? avgMinutes = resolvedTickets.Count > 0
            ? Math.Round(resolvedTickets.Average(t => (t.ResolvedAt!.Value - t.CreatedAt).TotalMinutes), 2)
            : null;

        return new TicketStatsResponse(
            TotalTickets: total,
            ByStatus: statusAggregation.ToDictionary(x => x.Status, x => x.Count),
            ByPriority: priorityAggregation.ToDictionary(x => x.Priority, x => x.Count),
            AverageResolutionMinutes: avgMinutes
        );
    }
}
