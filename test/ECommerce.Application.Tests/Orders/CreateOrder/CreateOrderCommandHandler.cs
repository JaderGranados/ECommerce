using ECommerce.Application.Orders.CreateOrder;
using ECommerce.Application.Tests.Common.Persistence;

namespace ECommerce.Application.Tests.Orders.CreateOrder;

public class CreateOrderCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCreateOrderAndSaveChanges()
    {
        // Arrange
        var unitOfWork = new FakeUnitOfWork();
        var orderRepository = new FakeOrderRepository();

        var handler =
            new CreateOrderCommandHandler(unitOfWork, orderRepository);

        var command = new CreateOrderCommand(
            Guid.NewGuid(),
            "USD",
            [
                new CreateOrderItemCommand(
                Guid.NewGuid(),
                "Mechanical Keyboard",
                100m,
                2)
            ]);

        // Act
        var orderId = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, orderId);
        Assert.Equal(1, unitOfWork.SaveChangesCalls);
    }
}