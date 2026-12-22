using MongoDB.Bson.Serialization.Attributes;

namespace TicketService.Api.Domain.Entities;

public class TicketComment
{
    [BsonElement("commentId")]
    public string CommentId { get; set; } = Guid.NewGuid().ToString("N")[..8];

    [BsonElement("author")]
    public string Author { get; set; } = string.Empty;

    [BsonElement("text")]
    public string Text { get; set; } = string.Empty;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
