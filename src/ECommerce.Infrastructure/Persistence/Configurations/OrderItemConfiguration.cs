using ECommerce.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;

public sealed class OrderItemConfiguration
    : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(
        EntityTypeBuilder<OrderItem> builder)
    {

        builder.Ignore(item => item.Total);

        builder.HasKey(item => item.Id);
        builder.Property(item => item.Id)
            .HasConversion(
                id => id.Value,
                value => OrderItemId.Create(value)
            );

        builder.Property(item => item.Id)
            .ValueGeneratedNever();

        builder.Property(item => item.ProductId)
            .IsRequired();

        builder.Property(item => item.ProductName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(item => item.Quantity)
            .IsRequired();

        builder.OwnsOne(
            item => item.UnitPrice,
            money =>
            {
                money.Property(x => x.Amount)
                    .HasPrecision(18, 2)
                    .IsRequired();

                money.Property(x => x.Currency)
                    .HasMaxLength(3)
                    .IsRequired();
            });
    }
}