using ECommerce.Domain.Common.Exceptions;

namespace ECommerce.Domain.Orders.Exceptions;

public sealed class ShippingAddressCannotBeChangedException(OrderId orderId, OrderStatus orderStatus) : 
    DomainException($"Order '{orderId.Value}' with status '{orderStatus}' cannot have its shipping address changed.")
{
    public OrderId OrderId { get; } = orderId;
    public OrderStatus OrderStatus { get; } = orderStatus;
}