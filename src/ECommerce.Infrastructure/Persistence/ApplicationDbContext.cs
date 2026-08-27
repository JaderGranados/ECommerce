using ECommerce.Application.Common.Events;
using ECommerce.Application.Common.Persistence;
using ECommerce.Domain.Common;
using ECommerce.Domain.Orders;
using ECommerce.Infrastructure.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence;

public sealed class ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IDomainEventDispatcher domainEventDispatcher
    ) : DbContext(options), IUnitOfWork
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OutboxMessage> OutboxMessages =>
        Set<OutboxMessage>();

    #region Overrides
    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await base.SaveChangesAsync(
            cancellationToken);

        var aggregates = GetTrackedAggregates();
        var domainEvents = GetDomainEvents(aggregates);

        foreach (var domainEvent in domainEvents)
        {
            await domainEventDispatcher.Dispatch(
                [domainEvent],
                cancellationToken);
        }

        foreach (var aggregate in aggregates)
        {
            aggregate.ClearDomainEvents();
        }

        return result;
    }
    #endregion Overrides

    private IEnumerable<IAggregateRoot> GetTrackedAggregates()
    {
        return ChangeTracker
            .Entries<IAggregateRoot>()
            .Select(entry => entry.Entity);
    }

    private static IEnumerable<IDomainEvent> GetDomainEvents(
        IEnumerable<IAggregateRoot> aggregates)
    {
        return aggregates
            .SelectMany(aggregate => aggregate.DomainEvents);
    }
}