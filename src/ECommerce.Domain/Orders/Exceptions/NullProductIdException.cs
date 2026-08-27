using ECommerce.Domain.Common.Exceptions;

namespace ECommerce.Domain.Orders.Exceptions;

public sealed class NullProductIdException : DomainException
{
    public NullProductIdException() : base("Product ID cannot be null.")
    {
    }
}