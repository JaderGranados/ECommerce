using ECommerce.Application.Common.Events;
using ECommerce.Domain.Common;

namespace ECommerce.Infrastructure.Tests.Mocks;

public sealed class FakeDomainEventDispatcher
    : IDomainEventDispatcher
{
    public List<IDomainEvent> DispatchedEvents { get; } = [];

    public Task Dispatch(
        IReadOnlyCollection<IDomainEvent> domainEvents,
        CancellationToken cancellationToken)
    {
        DispatchedEvents.AddRange(domainEvents);

        return Task.CompletedTask;
    }
}