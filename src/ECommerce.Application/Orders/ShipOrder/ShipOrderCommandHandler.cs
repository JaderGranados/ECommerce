using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Persistence;
using ECommerce.Domain.Orders;
using MediatR;

namespace ECommerce.Application.Orders.ShipOrder;

public sealed class ShipOrderCommandHandler(
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ShipOrderCommand>
{
    public async Task Handle(
        ShipOrderCommand request,
        CancellationToken cancellationToken)
    {
        var orderId = OrderId.Create(request.OrderId);

        var order = await orderRepository.GetByIdAsync(
            orderId,
            cancellationToken) ?? throw new OrderNotFoundException(
                request.OrderId);
        order.Ship();

        await unitOfWork.SaveChangesAsync(
            cancellationToken);
    }
}