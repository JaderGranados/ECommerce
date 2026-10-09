namespace ECommerce.Infrastructure.Persistence.Outbox;

public sealed class OutboxMessage
{
    public Guid Id { get; private set; }
    public string Type { get; private set; }
    public string Payload { get; private set; }
    public DateTime OccurredOn { get; private set; }
    public DateTime? ProcessedOn { get; private set; }
    public string? Error { get; private set; }

    public int RetryCount { get; private set; } = 0;
    public DateTime? NextAttemptOn { get; private set; }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private OutboxMessage()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    {
        // Required by EF Core
    }

    public OutboxMessage(
        Guid id,
        string type,
        string payload,
        DateTime occurredOnUtc)
    {
        Id = id;
        Type = type;
        Payload = payload;
        OccurredOn = occurredOnUtc;
    }

    public void MarkAsProcessed(DateTime processedOnUtc)
    {
        ProcessedOn = processedOnUtc;
        Error = null;
        NextAttemptOn = null;
    }

    public void MarkAsFailed(string error, DateTime nextAttemptOnUtc)
    {
        Error = error;
        NextAttemptOn = nextAttemptOnUtc;
        RetryCount++;
    }
}