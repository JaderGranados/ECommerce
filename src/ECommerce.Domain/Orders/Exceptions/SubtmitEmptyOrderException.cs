using ECommerce.Domain.Common.Exceptions;

namespace ECommerce.Domain.Orders.Exceptions;

public sealed class SubmitEmptyOrderException(OrderId orderId) : 
    DomainException($"Order '{orderId.Value}' has no items and cannot be submitted.")
{
    public OrderId OrderId { get; } = orderId;
}