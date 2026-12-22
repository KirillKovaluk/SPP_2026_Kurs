namespace TicketService.Api.Infrastructure.Settings;

public class RedisSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public int ListCacheTtlSeconds { get; set; } = 60;
    public int StatsCacheTtlSeconds { get; set; } = 120;
}
