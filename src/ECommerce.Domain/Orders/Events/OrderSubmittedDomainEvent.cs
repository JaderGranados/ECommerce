using ECommerce.Domain.Common;

namespace ECommerce.Domain.Orders.Events;

public sealed record OrderSubmittedDomainEvent(
    OrderId OrderId,
    Guid CustomerId,
    Money Total) : DomainEvent;