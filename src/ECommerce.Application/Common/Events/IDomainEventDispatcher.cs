using ECommerce.Domain.Common;

namespace ECommerce.Application.Common.Events;

public interface IDomainEventDispatcher
{
    Task Dispatch(
        IReadOnlyCollection<IDomainEvent> domainEvents,
        CancellationToken cancellationToken);
}