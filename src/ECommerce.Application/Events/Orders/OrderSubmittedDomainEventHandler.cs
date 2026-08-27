using ECommerce.Application.Common.Events;
using ECommerce.Domain.Orders.Events;
using MediatR;

namespace ECommerce.Application.Events.Orders;

public sealed class OrderSubmittedDomainEventHandler
    : INotificationHandler<
        DomainEventNotification<OrderSubmittedDomainEvent>>
{
    public Task Handle(
        DomainEventNotification<OrderSubmittedDomainEvent> notification,
        CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        // Handle OrderSubmittedDomainEvent
        Console.WriteLine($"Order submitted: OrderId={domainEvent.OrderId}, CustomerId={domainEvent.CustomerId}");

        return Task.CompletedTask;
    }
}