using ECommerce.Domain.Common.Exceptions;

namespace ECommerce.Domain.Orders.Exceptions;

public sealed class NullProductNameException(Guid productId) : 
    DomainException($"The product with '{productId}' has a null name.")
{
    public Guid ProductId { get; } = productId;
}