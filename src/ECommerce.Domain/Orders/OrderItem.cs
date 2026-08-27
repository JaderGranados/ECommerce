using ECommerce.Domain.Common;
using ECommerce.Domain.Orders.Exceptions;

namespace ECommerce.Domain.Orders;

public sealed class OrderItem : Entity<OrderItemId>
{
    public Guid ProductId { get; private set; }

    public string ProductName { get; private set; }

    public Money UnitPrice { get; private set; }

    public Money Total => UnitPrice.Multiply(Quantity);

    public int Quantity { get; private set; }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private OrderItem()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    {
        // Required by EF Core
    }
    
    private OrderItem(
        OrderItemId id,
        Guid productId,
        string productName,
        Money unitPrice,
        int quantity)
        : base(id)
    {
        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    public static OrderItem Create(
        Guid productId,
        string productName,
        Money unitPrice,
        int quantity)
    {
        if (productId == Guid.Empty)
            throw new NullProductIdException();

        if (string.IsNullOrWhiteSpace(productName))
            throw new NullProductNameException(productId);

        if (unitPrice == null)
            throw new NullUnitPriceException(productId);

        if (quantity <= 0)
            throw new QuantityNotGreaterThanZeroException(productId, quantity);

        return new OrderItem(
            OrderItemId.Create(),
            productId,
            productName,
            unitPrice,
            quantity);
    }

    internal void ChangeQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new QuantityNotGreaterThanZeroException(ProductId, quantity);

        Quantity = quantity;
    }

    internal void IncreaseQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new QuantityNotGreaterThanZeroException(ProductId, quantity);

        Quantity += quantity;
    }
}