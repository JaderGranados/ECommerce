using ECommerce.Domain.Common.Exceptions;

namespace ECommerce.Domain.Orders.Exceptions;

public sealed class QuantityNotGreaterThanZeroException(Guid productId, int quantity) : 
    DomainException($"The product with '{productId}' has a quantity of '{quantity}' which is less than or equal to zero.")
{
    public Guid ProductId { get; } = productId;
    public int Quantity { get; } = quantity;
}