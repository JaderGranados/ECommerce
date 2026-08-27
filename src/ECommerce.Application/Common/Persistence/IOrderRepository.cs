namespace ECommerce.Application.Common.Persistence;
using ECommerce.Domain.Orders;

public interface IOrderRepository
{
    void Add(Order order);
    Task<Order?> GetByIdAsync(
        OrderId orderId,
        CancellationToken cancellationToken);
}