using ECommerce.Application.Common.Events;
using ECommerce.Domain.Orders.Events;
using MediatR;

namespace ECommerce.Application.Events.Orders;

public sealed class OrderPaidDomainEventHandler
    : INotificationHandler<
        DomainEventNotification<OrderPaidDomainEvent>>
{
    public Task Handle(
        DomainEventNotification<OrderPaidDomainEvent> notification,
        CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        // Handle OrderPaidDomainEvent
        Console.WriteLine($"Order paid: OrderId={domainEvent.OrderId}");

        return Task.CompletedTask;
    }
}