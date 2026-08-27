using System.Text.Json;
using ECommerce.Domain.Common;

namespace ECommerce.Infrastructure.Persistence.Outbox;

public sealed class OutboxMessageFactory
{
    private readonly JsonSerializerOptions serializerOptions;

    public OutboxMessageFactory()
    {
        serializerOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public OutboxMessage Create(IDomainEvent domainEvent)
    {
        var type = domainEvent.GetType();

        var payload = JsonSerializer.Serialize(
            domainEvent,
            type,
            serializerOptions);

        return new OutboxMessage(
            Guid.NewGuid(),
            type.FullName!,
            payload,
            DateTime.UtcNow);
    }
}