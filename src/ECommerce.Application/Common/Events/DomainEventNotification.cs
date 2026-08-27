using ECommerce.Domain.Common;
using MediatR;

namespace ECommerce.Application.Common.Events;

public sealed record DomainEventNotification<TDomainEvent>(
    TDomainEvent DomainEvent) : INotification
    where TDomainEvent : IDomainEvent;