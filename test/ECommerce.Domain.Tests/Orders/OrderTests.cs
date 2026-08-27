using ECommerce.Domain.Common;
using ECommerce.Domain.Orders;
using ECommerce.Domain.Orders.Events;
using ECommerce.Domain.Orders.Exceptions;

namespace ECommerce.Domain.Tests.Orders;

[Collection("OrderTests")]
public class OrderTests
{
    private static readonly Guid CustomerId =
        Guid.NewGuid();

    private static readonly Guid ProductId =
        Guid.NewGuid();

    private static readonly string Currency = "USD";

    [Fact]
    public void Create_Should_CreateDraftOrder()
    {
        // Arrange & Act
        var order = Order.Create(CustomerId, Currency);

        // Assert
        Assert.NotEqual(default, order.Id);
        Assert.Equal(CustomerId, order.CustomerId);
        Assert.Equal(OrderStatus.Draft, order.Status);
        Assert.Empty(order.Items);
        Assert.Equal(Money.Create(0, Currency), order.SubTotal);
    }

    [Fact]
    public void AddItem_Should_AddItemToOrder()
    {
        // Arrange
        var order = Order.Create(CustomerId, Currency);

        // Act
        order.AddItem(
            ProductId,
            "Mechanical Keyboard",
            100,
            2);

        // Assert
        var item = Assert.Single(order.Items);

        Assert.Equal(ProductId, item.ProductId);
        Assert.Equal("Mechanical Keyboard", item.ProductName);
        Assert.Equal(Money.Create(100, Currency), item.UnitPrice);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(Money.Create(200, Currency), item.Total);
        Assert.Equal(Money.Create(200, Currency), order.SubTotal);
    }

    [Fact]
    public void AddDifferentProducts_Should_CreateDifferentItems()
    {
        // Arrange
        var order = Order.Create(CustomerId, Currency);

        var secondProductId = Guid.NewGuid();

        // Act
        order.AddItem(
            ProductId,
            "Mechanical Keyboard",
            100m,
            1);

        order.AddItem(
            secondProductId,
            "Mouse",
            50m,
            2);

        // Assert
        Assert.Equal(2, order.Items.Count);
        Assert.Equal(Money.Create(200m, Currency), order.SubTotal);
    }

    [Fact]
    public void AddItem_WithZeroQuantity_Should_Throw()
    {
        // Arrange
        var order = Order.Create(CustomerId, Currency);

        // Act & Assert
        Assert.Throws<QuantityNotGreaterThanZeroException>(() =>
            order.AddItem(
                ProductId,
                "Mechanical Keyboard",
                100m,
                0));
    }

    [Fact]
    public void AddItem_WithNegativeQuantity_Should_Throw()
    {
        // Arrange
        var order = Order.Create(CustomerId, Currency);

        // Act & Assert
        Assert.Throws<QuantityNotGreaterThanZeroException>(() =>
            order.AddItem(
                ProductId,
                "Mechanical Keyboard",
                100m,
                -1));
    }

    [Fact]
    public void AddItem_WithNegativePrice_Should_Throw()
    {
        // Arrange
        var order = Order.Create(CustomerId, Currency);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            order.AddItem(
                ProductId,
                "Mechanical Keyboard",
                -100m,
                1));
    }

    [Fact]
    public void Submit_WithoutItems_Should_Throw()
    {
        // Arrange
        var order = Order.Create(CustomerId, Currency);

        // Act & Assert
        Assert.Throws<SubmitEmptyOrderException>(() =>
            order.Submit());

        Assert.Equal(
            OrderStatus.Draft,
            order.Status);
    }

    [Fact]
    public void Submit_WithItems_Should_ChangeStatus()
    {
        // Arrange
        var order = Order.Create(CustomerId, Currency);

        order.AddItem(
            ProductId,
            "Mechanical Keyboard",
            100m,
            1);
        order.SetShippingAddress(CreateShippingAddress());

        // Act
        order.Submit();

        // Assert
        Assert.Equal(
            OrderStatus.PendingPayment,
            order.Status);
    }

    [Fact]
    public void AddItem_ToSubmittedOrder_Should_Throw()
    {
        // Arrange
        var order = Order.Create(CustomerId, Currency);

        order.AddItem(
            ProductId,
            "Mechanical Keyboard",
            100m,
            1);

        order.SetShippingAddress(CreateShippingAddress());
        order.Submit();

        // Act & Assert
        Assert.Throws<OrderMustBeInDraftStatusException>(() =>
            order.AddItem(
                Guid.NewGuid(),
                "Mouse",
                50m,
                1));
    }

    [Fact]
    public void RemoveItem_FromSubmittedOrder_Should_Throw()
    {
        // Arrange
        var order = Order.Create(CustomerId, Currency);

        order.AddItem(
            ProductId,
            "Mechanical Keyboard",
            100m,
            1);

        order.SetShippingAddress(CreateShippingAddress());
        order.Submit();

        // Act & Assert
        Assert.Throws<OrderMustBeInDraftStatusException>(() =>
            order.RemoveItem(ProductId));
    }

    [Fact]
    public void ChangeQuantity_OnSubmittedOrder_Should_Throw()
    {
        // Arrange
        var order = Order.Create(CustomerId, Currency);

        order.AddItem(
            ProductId,
            "Mechanical Keyboard",
            100m,
            1);

        order.SetShippingAddress(CreateShippingAddress());

        order.Submit();

        // Act & Assert
        Assert.Throws<OrderMustBeInDraftStatusException>(() =>
            order.ChangeItemQuantity(ProductId, 5));
    }

    [Fact]
    public void RemoveItem_Should_RemoveProduct()
    {
        // Arrange
        var order = Order.Create(CustomerId, Currency);

        order.AddItem(
            ProductId,
            "Mechanical Keyboard",
            100m,
            1);

        // Act
        order.RemoveItem(ProductId);

        // Assert
        Assert.Empty(order.Items);
        Assert.Equal(Money.Create(0, Currency), order.SubTotal);
    }

    [Fact]
    public void ChangeItemQuantity_Should_UpdateQuantity()
    {
        // Arrange
        var order = Order.Create(CustomerId, Currency);

        order.AddItem(
            ProductId,
            "Mechanical Keyboard",
            100m,
            2);

        // Act
        order.ChangeItemQuantity(ProductId, 5);

        // Assert
        var item = Assert.Single(order.Items);

        Assert.Equal(5, item.Quantity);
        Assert.Equal(Money.Create(500m, Currency), item.Total);
        Assert.Equal(Money.Create(500m, Currency), order.SubTotal);
    }

    [Fact]
    public void ChangeItemQuantity_WithZero_Should_Throw()
    {
        // Arrange
        var order = Order.Create(CustomerId, Currency);

        order.AddItem(
            ProductId,
            "Mechanical Keyboard",
            100m,
            2);

        // Act & Assert
        Assert.Throws<QuantityNotGreaterThanZeroException>(() =>
            order.ChangeItemQuantity(
                ProductId,
                0));
    }

    [Fact]
    public void ChangeQuantity_ForNonExistingProduct_Should_Throw()
    {
        // Arrange
        var order = Order.Create(CustomerId, Currency);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            order.ChangeItemQuantity(
                Guid.NewGuid(),
                5));
    }

    [Fact]
    public void Cancel_DraftOrder_Should_ChangeStatus()
    {
        // Arrange
        var order = Order.Create(CustomerId, Currency);

        // Act
        order.Cancel();

        // Assert
        Assert.Equal(
            OrderStatus.Cancelled,
            order.Status);
    }

    [Fact]
    public void Cancel_PendingPaymentOrder_Should_ChangeStatus()
    {
        // Arrange
        var order = Order.Create(CustomerId, Currency);

        order.AddItem(
            ProductId,
            "Mechanical Keyboard",
            100m,
            1);

        order.SetShippingAddress(CreateShippingAddress());
        order.Submit();

        // Act
        order.Cancel();

        // Assert
        Assert.Equal(
            OrderStatus.Cancelled,
            order.Status);
    }

    [Fact]
    public void Submit_ShouldRaiseOrderSubmittedDomainEvent()
    {
        // Arrange
        var order = Order.Create(
            CustomerId,
            "USD");

        order.AddItem(
            ProductId,
            "Mechanical Keyboard",
            100m,
            2);

        order.SetShippingAddress(CreateShippingAddress());
        // Act
        order.Submit();

        // Assert
        var domainEvent = Assert.Single(
            order.DomainEvents);

        var submittedEvent =
            Assert.IsType<OrderSubmittedDomainEvent>(
                domainEvent);

        Assert.Equal(order.Id, submittedEvent.OrderId);
        Assert.Equal(
            order.CustomerId,
            submittedEvent.CustomerId);

        Assert.Equal(
            Money.Create(200m, "USD"),
            submittedEvent.Total);
    }

    [Fact]
    public void Submit_WithoutItems_ShouldNotRaiseDomainEvent()
    {
        // Arrange
        var order = Order.Create(
            CustomerId,
            "USD");

        // Act
        Assert.Throws<SubmitEmptyOrderException>(
            () => order.Submit());

        // Assert
        Assert.Empty(order.DomainEvents);
    }

    [Fact]
    public void ClearDomainEvents_ShouldRemoveAllEvents()
    {
        // Arrange
        var order = Order.Create(
            CustomerId,
            "USD");

        order.AddItem(
            ProductId,
            "Keyboard",
            100m,
            1);

        order.SetShippingAddress(CreateShippingAddress());

        order.Submit();

        Assert.NotEmpty(order.DomainEvents);

        // Act
        order.ClearDomainEvents();

        // Assert
        Assert.Empty(order.DomainEvents);
    }

    [Fact]
    public void Pay_WhenOrderIsSubmitted_ShouldChangeStatusToPaid()
    {
        // Arrange
        var order = CreateOrderWithItem();

        order.SetShippingAddress(CreateShippingAddress());
        order.Submit();

        // Act
        order.Pay();

        // Assert
        Assert.Equal(
            OrderStatus.Paid,
            order.Status);
    }

    [Fact]
    public void Pay_WhenOrderIsDraft_ShouldThrow()
    {
        // Arrange
        var order = CreateOrderWithItem();

        // Act && Assert
        Assert.Throws<OrderCannotBePaidException>(() =>
            order.Pay());
    }

    [Fact]
    public void Pay_WhenOrderIsAlreadyPaid_ShouldThrow()
    {
        // Arrange
        var order = CreateOrderWithItem();

        order.SetShippingAddress(CreateShippingAddress());
        order.Submit();
        order.Pay();

        // Act && Assert
        Assert.Throws<OrderCannotBePaidException>(() =>
            order.Pay());
    }

    [Fact]
    public void Ship_WhenOrderIsPaid_ShouldChangeStatusToShipped()
    {
        // Arrange
        var order = CreateOrderWithItem();

        order.SetShippingAddress(CreateShippingAddress());
        order.Submit();
        order.Pay();

        // Act
        order.Ship();

        // Assert
        Assert.Equal(
            OrderStatus.Shipped,
            order.Status);
    }

    [Fact]
    public void Ship_WhenOrderIsDraft_ShouldThrow()
    {
        // Arrange
        var order = CreateOrderWithItem();

        // Act & Assert
        Assert.Throws<OrderCannotBeShippedException>(
            () => order.Ship());
    }

    [Fact]
    public void Ship_WhenOrderIsSubmitted_ShouldThrow()
    {
        // Arrange
        var order = CreateOrderWithItem();

        order.SetShippingAddress(CreateShippingAddress());
        order.Submit();

        // Act & Assert
        Assert.Throws<OrderCannotBeShippedException>(
            () => order.Ship());
    }

    [Fact]
    public void Ship_WhenOrderIsAlreadyShipped_ShouldThrow()
    {
        // Arrange
        var order = CreateOrderWithItem();

        order.SetShippingAddress(CreateShippingAddress());
        order.Submit();
        order.Pay();
        order.Ship();

        // Act & Assert
        Assert.Throws<OrderCannotBeShippedException>(
            () => order.Ship());
    }

    [Fact]
    public void Order_ShouldFollowExpectedLifecycle()
    {
        // Arrange
        var order = CreateOrderWithItem();

        // Act & Assert

        Assert.Equal(
            OrderStatus.Draft,
            order.Status);

        order.SetShippingAddress(CreateShippingAddress());
        order.Submit();

        Assert.Equal(
            OrderStatus.PendingPayment,
            order.Status);

        order.Pay();

        Assert.Equal(
            OrderStatus.Paid,
            order.Status);

        order.Ship();

        Assert.Equal(
            OrderStatus.Shipped,
            order.Status);
    }

    [Fact]
    public void SetShippingAddress_WhenOrderIsDraft_ShouldSetAddress()
    {
        // Arrange
        var order = CreateOrderWithItem();

        var address = CreateShippingAddress();

        // Act
        order.SetShippingAddress(address);

        // Assert
        Assert.Equal(address, order.ShippingAddress);
    }

    [Fact]
    public void SetShippingAddress_WhenOrderIsSubmitted_ShouldThrow()
    {
        // Arrange
        var order = CreateOrderWithItem();
        var address = CreateShippingAddress();

        order.SetShippingAddress(address);
        order.Submit();

        var newAddress = CreateShippingAddress();

        // Act & Assert
        Assert.Throws<ShippingAddressCannotBeChangedException>(
            () => order.SetShippingAddress(newAddress));
    }

    [Fact]
    public void SetShippingAddress_WhenOrderIsPaid_ShouldThrow()
    {
        // Arrange
        var order = CreateOrderWithItem();
        var address = CreateShippingAddress();

        order.SetShippingAddress(address);
        order.Submit();
        order.Pay();

        var newAddress = CreateShippingAddress();

        // Act & Assert
        Assert.Throws<ShippingAddressCannotBeChangedException>(
            () => order.SetShippingAddress(newAddress));
    }

    [Fact]
    public void AddItem_WhenProductAlreadyExists_ShouldChangeQuantity()
    {
        // Arrange
        var order = Order.Create(
            CustomerId,
            Currency);

        var productId = Guid.NewGuid();

        order.AddItem(
            productId,
            "Keyboard",
            100m,
            2);

        // Act
        order.AddItem(
            productId,
            "Keyboard",
            100m,
            3);

        // Assert
        Assert.Single(order.Items);

        var item = order.Items.First();

        Assert.Equal(3, item.Quantity);
    }

    private Address CreateShippingAddress()
    {
        return new Address(
            "123 Main St",
            "Cityville",
            "Stateville",
            "12345",
            "Countryland");
    }

    private Order CreateOrderWithItem()
    {
        var order = Order.Create(
            CustomerId,
            "USD");

        order.AddItem(
            ProductId,
            "Keyboard",
            100m,
            1);

        return order;
    }
}