using ECommerce.Application.Common.Persistence;
using ECommerce.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public sealed class OrderRepository (ApplicationDbContext context) : IOrderRepository
{
    public void Add(Order order)
    {
        context.Orders.Add(order);
    }

    public Task<Order?> GetByIdAsync(OrderId orderId, CancellationToken cancellationToken)
    {
        return context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(
                o => o.Id == orderId,
                cancellationToken);
    }
}