using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using StackExchange.Redis;
using TicketService.Api.Application.Interfaces;
using TicketService.Api.Application.Services;
using TicketService.Api.Infrastructure.Caching;
using TicketService.Api.Infrastructure.Persistence;
using TicketService.Api.Infrastructure.Settings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));
builder.Services.Configure<RedisSettings>(
    builder.Configuration.GetSection("RedisSettings"));

builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;
    return new MongoClient(settings.ConnectionString);
});

builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<RedisSettings>>().Value;
    return ConnectionMultiplexer.Connect(settings.ConnectionString);
});

builder.Services.AddSingleton<MongoTicketRepository>();
builder.Services.AddSingleton<ITicketRepository>(sp => sp.GetRequiredService<MongoTicketRepository>());
builder.Services.AddSingleton<ITicketAnalyticsRepository>(sp => sp.GetRequiredService<MongoTicketRepository>());
builder.Services.AddSingleton<ICacheService, RedisCacheService>();
builder.Services.AddScoped<IAdminAuthService, AdminAuthService>();
builder.Services.AddScoped<ITicketService, TicketService.Api.Application.Services.TicketService>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();