using ECommerce.Domain.Common;

namespace ECommerce.Domain.Orders.Events;

public sealed record OrderPaidDomainEvent(
    OrderId OrderId) : DomainEvent;