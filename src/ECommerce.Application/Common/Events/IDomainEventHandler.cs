using ECommerce.Domain.Common;

namespace ECommerce.Application.Common.Events;

public interface IDomainEventHandler<in TDomainEvent>
    where TDomainEvent : IDomainEvent
{
    Task Handle(
        TDomainEvent domainEvent,
        CancellationToken cancellationToken);
}