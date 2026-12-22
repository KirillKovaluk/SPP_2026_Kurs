using Microsoft.Extensions.Options;
using TicketService.Api.Application.DTOs;
using TicketService.Api.Application.Interfaces;
using TicketService.Api.Domain.Entities;
using TicketService.Api.Infrastructure.Settings;

namespace TicketService.Api.Application.Services;

public class TicketService : ITicketService
{
    private const string TicketsListCacheKey = "tickets:list";
    private const string TicketsStatsCacheKey = "tickets:stats";

    private readonly ITicketRepository _repository;
    private readonly ITicketAnalyticsRepository _analyticsRepository;
    private readonly ICacheService _cache;
    private readonly RedisSettings _redisSettings;

    public TicketService(
        ITicketRepository repository,
        ITicketAnalyticsRepository analyticsRepository,
        ICacheService cache,
        IOptions<RedisSettings> redisOptions)
    {
        _repository = repository;
        _analyticsRepository = analyticsRepository;
        _cache = cache;
        _redisSettings = redisOptions.Value;
    }

    public async Task<(List<Ticket> Items, bool FromCache)> GetTicketsAsync(CancellationToken ct = default)
    {
        var cached = await _cache.GetAsync<List<Ticket>>(TicketsListCacheKey, ct);
        if (cached is not null)
            return (cached, true);

        var tickets = await _repository.GetAllAsync(50, ct);
        await _cache.SetAsync(
            TicketsListCacheKey,
            tickets,
            TimeSpan.FromSeconds(_redisSettings.ListCacheTtlSeconds),
            ct);

        return (tickets, false);
    }

    public Task<Ticket?> GetTicketByIdAsync(string id, CancellationToken ct = default)
        => _repository.GetByIdAsync(id, ct);

    public async Task<Ticket> CreateTicketAsync(CreateTicketRequest request, CancellationToken ct = default)
    {
        var ticket = new Ticket
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            Category = string.IsNullOrWhiteSpace(request.Category) ? "general" : request.Category,
            Author = request.Author,
            Tags = request.Tags ?? []
        };

        ticket.Initialize();

        await _repository.CreateAsync(ticket, ct);
        await InvalidateCacheAsync();

        return ticket;
    }

    public async Task<Ticket?> ChangeStatusAsync(string id, ChangeStatusRequest request, CancellationToken ct = default)
    {
        var ticket = await _repository.GetByIdAsync(id, ct);
        if (ticket is null)
            return null;

        ticket.ChangeStatus(request.Status, request.ChangedBy, request.Assignee);

        await _repository.UpdateAsync(ticket, ct);
        await InvalidateCacheAsync();

        return ticket;
    }

    public async Task<Ticket?> AddCommentAsync(string id, AddCommentRequest request, CancellationToken ct = default)
    {
        var ticket = await _repository.GetByIdAsync(id, ct);
        if (ticket is null)
            return null;

        ticket.AddComment(request.Author, request.Text);

        await _repository.UpdateAsync(ticket, ct);
        await InvalidateCacheAsync();

        return ticket;
    }

    public async Task<bool> DeleteTicketAsync(string id, CancellationToken ct = default)
    {
        var deleted = await _repository.DeleteAsync(id, ct);
        if (deleted)
            await InvalidateCacheAsync();

        return deleted;
    }

    public async Task<(TicketStatsResponse Stats, bool FromCache)> GetStatsAsync(CancellationToken ct = default)
    {
        var cached = await _cache.GetAsync<TicketStatsResponse>(TicketsStatsCacheKey, ct);
        if (cached is not null)
            return (cached, true);

        var stats = await _analyticsRepository.GetStatisticsAsync(ct);
        await _cache.SetAsync(
            TicketsStatsCacheKey,
            stats,
            TimeSpan.FromSeconds(_redisSettings.StatsCacheTtlSeconds),
            ct);

        return (stats, false);
    }

    private Task InvalidateCacheAsync()
        => _cache.RemoveAsync(TicketsListCacheKey, TicketsStatsCacheKey);
}
