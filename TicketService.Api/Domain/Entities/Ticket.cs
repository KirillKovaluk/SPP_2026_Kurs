using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using TicketService.Api.Domain.Enums;

namespace TicketService.Api.Domain.Entities;

public class Ticket
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    [BsonElement("title")]
    public string Title { get; set; } = string.Empty;

    [BsonElement("description")]
    public string Description { get; set; } = string.Empty;

    [BsonElement("status")]
    [BsonRepresentation(BsonType.String)]
    public TicketStatus Status { get; set; } = TicketStatus.New;

    [BsonElement("priority")]
    [BsonRepresentation(BsonType.String)]
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;

    [BsonElement("category")]
    public string Category { get; set; } = "general";

    [BsonElement("author")]
    public UserInfo Author { get; set; } = new();

    [BsonElement("assignee")]
    public UserInfo? Assignee { get; set; }

    [BsonElement("tags")]
    public List<string> Tags { get; set; } = [];

    [BsonElement("comments")]
    public List<TicketComment> Comments { get; set; } = [];

    [BsonElement("history")]
    public List<StatusHistoryEntry> History { get; set; } = [];

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("resolvedAt")]
    public DateTime? ResolvedAt { get; set; }

    public void Initialize()
    {
        var now = DateTime.UtcNow;
        Status = TicketStatus.New;
        CreatedAt = now;
        UpdatedAt = now;
        History =
        [
            new StatusHistoryEntry
            {
                Status = TicketStatus.New,
                ChangedAt = now,
                ChangedBy = Author.UserId
            }
        ];
    }

    public void ChangeStatus(TicketStatus newStatus, string changedBy, UserInfo? assignee = null)
    {
        if (Status == TicketStatus.Closed)
            throw new InvalidOperationException("Нельзя изменить статус закрытой заявки.");

        if (Status == newStatus)
            throw new InvalidOperationException($"Заявка уже находится в статусе {newStatus}.");

        var now = DateTime.UtcNow;
        Status = newStatus;
        UpdatedAt = now;

        if (assignee is not null)
            Assignee = assignee;

        if (newStatus is TicketStatus.Resolved or TicketStatus.Closed && ResolvedAt is null)
            ResolvedAt = now;

        History.Add(new StatusHistoryEntry
        {
            Status = newStatus,
            ChangedAt = now,
            ChangedBy = changedBy
        });
    }

    public TicketComment AddComment(string author, string text)
    {
        var comment = new TicketComment
        {
            Author = author,
            Text = text,
            CreatedAt = DateTime.UtcNow
        };

        Comments.Add(comment);
        UpdatedAt = DateTime.UtcNow;
        return comment;
    }
}