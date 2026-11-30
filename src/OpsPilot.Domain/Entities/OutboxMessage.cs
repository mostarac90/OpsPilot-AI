using OpsPilot.Domain.Common;
using OpsPilot.Domain.Exceptions;

namespace OpsPilot.Domain.Entities;

public class OutboxMessage : Entity
{
    private OutboxMessage()
    {
    }

    public OutboxMessage(string type, string payload, DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(type))
        {
            throw new DomainException("type must not be empty.");
        }

        if (string.IsNullOrWhiteSpace(payload))
        {
            throw new DomainException("payload must not be empty.");
        }

        Type = type;
        Payload = payload;
        CreatedAt = createdAt;
    }

    public string Type { get; private set; } = string.Empty;

    public string Payload { get; private set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? ProcessedAt { get; private set; }

    public void MarkAsProcessed(DateTimeOffset processedAt)
    {
        if (ProcessedAt is not null)
        {
            throw new DomainException("Outbox message has already been processed.");
        }

        ProcessedAt = processedAt;
    }
}
