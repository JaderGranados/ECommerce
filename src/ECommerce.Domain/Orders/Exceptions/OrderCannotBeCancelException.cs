using ECommerce.Domain.Common.Exceptions;

namespace ECommerce.Domain.Orders.Exceptions;

public sealed class OrderCannotBeCancelException(OrderId orderId, OrderStatus orderStatus) : 
    DomainException($"Order '{orderId.Value}' is in {orderStatus} status and cannot be cancelled.")
{
    public OrderId OrderId { get; } = orderId;
    public OrderStatus OrderStatus { get; } = orderStatus;
}