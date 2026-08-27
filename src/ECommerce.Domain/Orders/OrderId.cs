namespace ECommerce.Domain.Orders;

public readonly record struct OrderId(Guid Value)
{
    public static OrderId Create() => new(Guid.NewGuid());
    public static OrderId Create(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException(
                "Order ID cannot be empty.",
                nameof(value));

        return new OrderId(value);
    }
    public override readonly string ToString() => Value.ToString();
}