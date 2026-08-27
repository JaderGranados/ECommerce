using ECommerce.Domain.Common.Exceptions;

namespace ECommerce.Domain.Orders.Exceptions;

public sealed class SubmitOrderWithoutShippingAddressException(OrderId orderId) : 
    DomainException($"Order '{orderId.Value}' cannot be submitted without a shipping address.")
{
    public OrderId OrderId { get; } = orderId;
}