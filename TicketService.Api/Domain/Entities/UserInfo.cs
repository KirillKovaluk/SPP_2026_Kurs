using MongoDB.Bson.Serialization.Attributes;

namespace TicketService.Api.Domain.Entities;

public class UserInfo
{
    [BsonElement("userId")]
    public string UserId { get; set; } = string.Empty;

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("email")]
    public string? Email { get; set; }
}
