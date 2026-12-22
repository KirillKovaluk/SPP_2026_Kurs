using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using TicketService.Api.Domain.Enums;

namespace TicketService.Api.Domain.Entities;

public class StatusHistoryEntry
{
    [BsonElement("status")]
    [BsonRepresentation(BsonType.String)]
    public TicketStatus Status { get; set; }

    [BsonElement("changedAt")]
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("by")]
    public string ChangedBy { get; set; } = string.Empty;
}
