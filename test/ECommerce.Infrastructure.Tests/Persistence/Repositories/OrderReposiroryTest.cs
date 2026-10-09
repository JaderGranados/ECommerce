using ECommerce.Domain.Orders;
using ECommerce.Infrastructure.Persistence;
using ECommerce.Infrastructure.Persistence.Outbox;
using ECommerce.Infrastructure.Persistence.Repositories;
using ECommerce.Infrastructure.Tests.Mocks;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Tests.Persistence.Repositories;

public class OrderRepositoryTests
{
    [Fact]
    public async Task GetByIdAsync_ShouldReturnOrderWithItems()
    {
        // Arrange
        var options =
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        var dispatcher = new FakeDomainEventDispatcher();

        await using (var context =
            new ApplicationDbContext(options, dispatcher))
        {
            var order = Order.Create(
                Guid.NewGuid(),
                "USD");

            order.AddItem(
                Guid.NewGuid(),
                "Keyboard",
                100m,
                2);

            context.Orders.Add(order);

            await context.SaveChangesAsync();

            var orderId = order.Id;

            // Act
            var repository =
                new OrderRepository(context);

            var result =
                await repository.GetByIdAsync(
                    orderId, new CancellationToken());

            // Assert
            Assert.NotNull(result);
            Assert.Equal(orderId, result.Id);
            Assert.Single(result.Items);
        }
    }

    [Fact]
    public void MarkAsFailed_ShouldScheduleNextAttempt()
    {
        // Arrange
        var message = new OutboxMessage(
            Guid.NewGuid(),
            "SomeEvent",
            "{}",
            DateTime.UtcNow);

        var nextAttempt = DateTime.UtcNow.AddSeconds(5);

        // Act
        message.MarkAsFailed(
            "Something went wrong",
            nextAttempt);

        // Assert
        Assert.Equal(1, message.RetryCount);
        Assert.Equal(
            "Something went wrong",
            message.Error);

        Assert.Equal(
            nextAttempt,
            message.NextAttemptOn);

        Assert.Null(message.ProcessedOn);
    }

    [Fact]
    public void MarkAsProcessed_ShouldClearFailureInformation()
    {
        // Arrange
        var message = new OutboxMessage(
            Guid.NewGuid(),
            "SomeEvent",
            "{}",
            DateTime.UtcNow);

        message.MarkAsFailed(
            "Something went wrong",
            DateTime.UtcNow.AddSeconds(5));

        var processedOn = DateTime.UtcNow;

        // Act
        message.MarkAsProcessed(processedOn);

        // Assert
        Assert.Equal(
            processedOn,
            message.ProcessedOn);

        Assert.Null(message.Error);
        Assert.Null(message.NextAttemptOn);
    }
}