using ECommerce.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration
    : IEntityTypeConfiguration<Order>
{
    public void Configure(
        EntityTypeBuilder<Order> builder)
    {

        builder.Ignore(order => order.DomainEvents);
        builder.Ignore(order => order.SubTotal);

        builder.HasKey(order => order.Id);
        builder.Property(order => order.Id)
            .HasConversion(
                id => id.Value,
                value => OrderId.Create(value)
            );

        builder.Property(order => order.Id)
            .ValueGeneratedNever();

        builder.Property(order => order.CustomerId)
            .IsRequired();

        builder.Property(order => order.Status)
            .HasConversion<string>()
            .IsRequired();

        builder.HasMany(order => order.Items)
            .WithOne()
            .HasForeignKey("OrderId")
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .Navigation(order => order.Items)
            .UsePropertyAccessMode(
                PropertyAccessMode.Field);

        builder.OwnsOne(
            x => x.ShippingAddress,
            address =>
            {
                address.Property(x => x.Street)
                    .IsRequired()
                    .HasMaxLength(200);

                address.Property(x => x.City)
                    .IsRequired()
                    .HasMaxLength(100);

                address.Property(x => x.State)
                    .IsRequired()
                    .HasMaxLength(100);

                address.Property(x => x.ZipCode)
                    .IsRequired()
                    .HasMaxLength(20);

                address.Property(x => x.Country)
                    .IsRequired()
                    .HasMaxLength(100);
            });
    }
}