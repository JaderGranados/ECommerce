using ECommerce.Application.Common.Persistence;
using ECommerce.Domain.Orders;

internal sealed class FakeOrderRepository
    : IOrderRepository
{
    private readonly Dictionary<OrderId, Order> _orders = [];

    public void Add(Order order)
    {
        _orders[order.Id] = order;
    }

    public Task<Order?> GetByIdAsync(
        OrderId id,
        CancellationToken _)
    {
        _orders.TryGetValue(id, out var order);

        return Task.FromResult(order);
    }
}