using ECommerce.Domain.Orders;
using ECommerce.Infrastructure.Persistence;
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
}