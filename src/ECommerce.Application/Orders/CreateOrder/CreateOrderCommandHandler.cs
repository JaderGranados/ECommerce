using ECommerce.Application.Common.Persistence;
using ECommerce.Domain.Orders;
using MediatR;

namespace ECommerce.Application.Orders.CreateOrder;

public sealed class CreateOrderCommandHandler(
    IUnitOfWork unitOfWork,
    IOrderRepository orderRepository)
    : IRequestHandler<CreateOrderCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateOrderCommand request,
        CancellationToken cancellationToken)
    {
        var order = Order.Create(
            request.CustomerId,
            request.Currency);

        foreach (var item in request.Items)
        {

            order.AddItem(
                item.ProductId,
                item.ProductName,
                item.UnitPrice,
                item.Quantity);
        }

        orderRepository.Add(order);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);

        return order.Id.Value;
    }
}