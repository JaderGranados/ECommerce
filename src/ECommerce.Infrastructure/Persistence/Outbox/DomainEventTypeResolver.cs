using ECommerce.Domain.Common;

namespace ECommerce.Infrastructure.Persistence.Outbox;

public static class DomainEventTypeResolver
{
    public static Type Resolve(string typeName)
    {
        var type = Type.GetType(typeName) ?? throw new InvalidOperationException(
                $"Could not resolve domain event type '{typeName}'.");
        if (!typeof(IDomainEvent).IsAssignableFrom(type))
        {
            throw new InvalidOperationException(
                $"Type '{typeName}' is not a domain event.");
        }

        return type;
    }
}