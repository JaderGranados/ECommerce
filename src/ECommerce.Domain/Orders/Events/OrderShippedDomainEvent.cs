using ECommerce.Domain.Common;

namespace ECommerce.Domain.Orders.Events;

public sealed record OrderShippedDomainEvent(
    OrderId OrderId) : DomainEvent;