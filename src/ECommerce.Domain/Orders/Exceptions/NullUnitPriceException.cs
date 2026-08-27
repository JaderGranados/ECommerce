using ECommerce.Domain.Common.Exceptions;

namespace ECommerce.Domain.Orders.Exceptions;

public sealed class NullUnitPriceException(Guid productId) : 
    DomainException($"The product with '{productId}' has a null unit price.")
{
    public Guid ProductId { get; } = productId;
}