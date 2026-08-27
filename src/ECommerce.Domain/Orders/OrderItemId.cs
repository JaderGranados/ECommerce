namespace ECommerce.Domain.Orders;

public readonly record struct OrderItemId(Guid Value)
{
    public static OrderItemId Create() => new(Guid.NewGuid());
    public static OrderItemId Create(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException(
                "Order item ID cannot be empty.",
                nameof(value));

        return new OrderItemId(value);
    }
    public override readonly string ToString() => Value.ToString();
}