using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Tests.Common.Persistence;
using ECommerce.Domain.Orders;
using ECommerce.Domain.Orders.Exceptions;

namespace ECommerce.Application.Orders.SubmitOrder;

public class SubmitOrderCommandHandlerTest
{
    [Fact]
    public async Task Handle_ShouldSubmitOrder()
    {
        // Arrange
        var repository = new FakeOrderRepository();
        var unitOfWork = new FakeUnitOfWork();

        var order = Order.Create(
            Guid.NewGuid(),
            "USD");

        order.AddItem(
            Guid.NewGuid(),
            "Keyboard",
            100m,
            1);

        repository.Add(order);

        order.SetShippingAddress(new Domain.Common.Address(
            "123 Main St",
            "New York",
            "NY",
            "10001",
            "USA"));

        var handler =
            new SubmitOrderCommandHandler(
                repository,
                unitOfWork);

        var command =
            new SubmitOrderCommand(order.Id.Value);

        // Act
        await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        Assert.Equal(
            OrderStatus.PendingPayment,
            order.Status);

        Assert.Equal(
            1,
            unitOfWork.SaveChangesCalls);

        Assert.Single(order.DomainEvents);
    }

    [Fact]
    public async Task Handle_WhenOrderDoesNotExist_ShouldThrow()
    {
        // Arrange
        var repository = new FakeOrderRepository();
        var unitOfWork = new FakeUnitOfWork();

        var handler =
            new SubmitOrderCommandHandler(
                repository,
                unitOfWork);

        var command =
            new SubmitOrderCommand(
                Guid.NewGuid());

        // Act & Assert
        await Assert.ThrowsAsync<OrderNotFoundException>(
            () => handler.Handle(
                command,
                CancellationToken.None));

        Assert.Equal(
            0,
            unitOfWork.SaveChangesCalls);
    }

    [Fact]
    public async Task Handle_WhenOrderHasNoItems_ShouldFail()
    {
        // Arrange
        var repository = new FakeOrderRepository();
        var unitOfWork = new FakeUnitOfWork();

        var order = Order.Create(
            Guid.NewGuid(),
            "USD");

        repository.Add(order);

        var handler =
            new SubmitOrderCommandHandler(
                repository,
                unitOfWork);

        var command =
            new SubmitOrderCommand(order.Id.Value);

        // Act & Assert
        await Assert.ThrowsAsync<SubmitEmptyOrderException>(
            () => handler.Handle(
                command,
                CancellationToken.None));

        Assert.Equal(
            OrderStatus.Draft,
            order.Status);

        Assert.Empty(order.DomainEvents);

        Assert.Equal(
            0,
            unitOfWork.SaveChangesCalls);
    }
}