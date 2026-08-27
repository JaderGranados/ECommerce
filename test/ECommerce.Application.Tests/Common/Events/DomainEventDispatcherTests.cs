using ECommerce.Application.Common.Events;
using ECommerce.Domain.Common;
using ECommerce.Domain.Orders;
using ECommerce.Domain.Orders.Events;
using MediatR;
using Moq;

namespace ECommerce.Application.Tests.Common.Events;

public class DomainEventDispatcherTests
{
    [Fact]
    public async Task Dispatch_ShouldPublishDomainEvent()
    {
        // Arrange
        var publisher = new Mock<IPublisher>();

        var dispatcher =
            new DomainEventDispatcher(publisher.Object);

        var orderId = new OrderId(Guid.NewGuid());

        var domainEvent =
            new OrderSubmittedDomainEvent(
                orderId,
                Guid.NewGuid(),
                Money.Create(100m, "USD"));

        // Act
        await dispatcher.Dispatch(
            [domainEvent],
            CancellationToken.None);

        // Assert
        publisher.Verify(
            x => x.Publish(
                It.Is<INotification>(
                    notification =>
                        notification is DomainEventNotification<
                            OrderSubmittedDomainEvent>),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Dispatch_WithMultipleEvents_ShouldPublishAllEvents()
    {
        // Arrange
        var publisher = new Mock<IPublisher>();

        var dispatcher =
            new DomainEventDispatcher(publisher.Object);

        var events = new IDomainEvent[]
        {
        new OrderSubmittedDomainEvent(
            new OrderId(Guid.NewGuid()),
            Guid.NewGuid(),
            Money.Create(100m, "USD")),

        new OrderSubmittedDomainEvent(
            new OrderId(Guid.NewGuid()),
            Guid.NewGuid(),
            Money.Create(200m, "USD"))
        };

        // Act
        await dispatcher.Dispatch(
            events,
            CancellationToken.None);

        // Assert
        publisher.Verify(
            x => x.Publish(
                It.IsAny<INotification>(),
                It.IsAny<CancellationToken>()),
            Times.Exactly(2));
    }
}