using ECommerce.Domain.Common;
using ECommerce.Domain.Orders;
using ECommerce.Domain.Orders.Events;
using ECommerce.Infrastructure.Persistence;
using ECommerce.Infrastructure.Persistence.Outbox;
using ECommerce.Infrastructure.Tests.Mocks;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Common.Persistence.Tests;

public class ApplicationDbContextTests
{
    [Fact]
    public async Task SaveChanges_ShouldDispatchDomainEvents()
    {
        // Arrange
        var dispatcher = new FakeDomainEventDispatcher();

        var options =
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        await using var context =
            new ApplicationDbContext(
                options,
                dispatcher);

        var order = Order.Create(
            Guid.NewGuid(),
            "USD");

        order.AddItem(
            Guid.NewGuid(),
            "Keyboard",
            100m,
            1);

        order.SetShippingAddress(new Address(
            "123 Main St",
            "Anytown",
            "CA",
            "12345",
            "USA"
        ));
        order.Submit();

        context.Orders.Add(order);

        // Act
        await context.SaveChangesAsync();

        // Assert
        var domainEvent =
            Assert.Single(dispatcher.DispatchedEvents);

        Assert.IsType<OrderSubmittedDomainEvent>(
            domainEvent);
    }

    [Fact]
    public async Task SaveChanges_ShouldClearDomainEvents()
    {
        // Arrange
        var dispatcher = new FakeDomainEventDispatcher();

        var options =
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        await using var context =
            new ApplicationDbContext(
                options,
                dispatcher);

        var order = Order.Create(
            Guid.NewGuid(),
            "USD");

        order.AddItem(
            Guid.NewGuid(),
            "Keyboard",
            100m,
            1);

        var address = new Address(
            "123 Main St",
            "Anytown",
            "CA",
            "12345",
            "USA"
        );

        order.SetShippingAddress(address);
        order.Submit();

        context.Orders.Add(order);

        // Act
        await context.SaveChangesAsync();

        // Assert
        Assert.Empty(order.DomainEvents);
    }

    [Fact]
    public void Create_ShouldSerializeDomainEvent()
    {
        // Arrange
        var orderId = OrderId.Create(Guid.NewGuid());

        var domainEvent =
            new OrderSubmittedDomainEvent(orderId, Guid.NewGuid(), Money.Create(100m, "USD"));

        var factory = new OutboxMessageFactory();

        // Act
        var message = factory.Create(domainEvent);

        // Assert
        Assert.Equal(
            typeof(OrderSubmittedDomainEvent).FullName,
            message.Type);

        Assert.Contains(
            orderId.Value.ToString(),
            message.Payload);

        Assert.Null(message.ProcessedOn);
        Assert.Null(message.Error);
    }
}