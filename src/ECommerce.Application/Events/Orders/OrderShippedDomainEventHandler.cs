using ECommerce.Application.Common.Events;
using ECommerce.Domain.Orders.Events;
using MediatR;

namespace ECommerce.Application.Events.Orders;

public sealed class OrderShippedDomainEventHandler
    : INotificationHandler<
        DomainEventNotification<OrderShippedDomainEvent>>
{
    public Task Handle(
        DomainEventNotification<OrderShippedDomainEvent> notification,
        CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        // Handle OrderShippedDomainEvent
        Console.WriteLine($"Order shipped: OrderId={domainEvent.OrderId}, ShippingDate={domainEvent.OccurredOn}");

        return Task.CompletedTask;
    }
}