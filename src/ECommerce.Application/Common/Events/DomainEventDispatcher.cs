using ECommerce.Domain.Common;
using MediatR;

namespace ECommerce.Application.Common.Events;

public sealed class DomainEventDispatcher(
    IPublisher publisher) : IDomainEventDispatcher
{
    public async Task Dispatch(
        IReadOnlyCollection<IDomainEvent> domainEvents,
        CancellationToken cancellationToken)
    {
        foreach (var domainEvent in domainEvents)
        {
            var notificationType =
                typeof(DomainEventNotification<>)
                    .MakeGenericType(domainEvent.GetType());

            var notification =
                Activator.CreateInstance(
                    notificationType,
                    domainEvent)!;

            await publisher.Publish(
                (INotification)notification,
                cancellationToken);
        }
    }
}