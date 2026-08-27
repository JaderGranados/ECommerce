using ECommerce.Domain.Common.Exceptions;

namespace ECommerce.Domain.Orders.Exceptions;

public sealed class OrderMustBeInDraftStatusException(OrderId orderId, OrderStatus orderStatus) : 
    DomainException($"Order '{orderId.Value}' is in {orderStatus} status and must be in draft status to perform this operation.")
{
    public OrderId OrderId { get; } = orderId;
    public OrderStatus OrderStatus { get; } = orderStatus;
}