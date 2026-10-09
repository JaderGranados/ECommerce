using System.Text.Json;
using ECommerce.Application.Common.Events;
using ECommerce.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Outbox;

public sealed class OutboxProcessor(
    ApplicationDbContext context,
    IDomainEventDispatcher domainEventDispatcher)
    : IOutboxProcessor
{
    private readonly JsonSerializerOptions serializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task ProcessAsync(
        CancellationToken cancellationToken)
    {
        var messages = await context.OutboxMessages
            .Where(x => 
                x.ProcessedOn == null
                && (x.NextAttemptOn == null || x.NextAttemptOn <= DateTime.UtcNow)
            )
            .OrderBy(x => x.OccurredOn)
            .Take(20)
            .ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                var eventType =
                    DomainEventTypeResolver.Resolve(message.Type);

                var domainEvent =
                    (IDomainEvent?)JsonSerializer.Deserialize(
                        message.Payload,
                        eventType,
                        serializerOptions) ?? throw new InvalidOperationException(
                        $"Could not deserialize outbox message '{message.Id}'.");
                await domainEventDispatcher.Dispatch(
                    [domainEvent],
                    cancellationToken);

                message.MarkAsProcessed(
                    DateTime.UtcNow);
            }
            catch (Exception exception)
            {
                message.MarkAsFailed(
                    exception.Message, DateTime.UtcNow.AddSeconds(5));
            }
        }

        await context.SaveChangesAsync(
            cancellationToken);
    }
}