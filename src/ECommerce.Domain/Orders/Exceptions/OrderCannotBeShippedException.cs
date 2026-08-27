using ECommerce.Domain.Common.Exceptions;

namespace ECommerce.Domain.Orders.Exceptions;

public sealed class OrderCannotBeShippedException(OrderId orderId) : 
    DomainException($"Order '{orderId.Value}' cannot be shipped because it is not in the 'Paid' status.")
{
    public OrderId OrderId { get; } = orderId;
}