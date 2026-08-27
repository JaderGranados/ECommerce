using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Persistence;
using ECommerce.Domain.Orders;
using MediatR;

namespace ECommerce.Application.Orders.PayOrder;

public sealed class PayOrderCommandHandler(
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PayOrderCommand>
{
    public async Task Handle(
        PayOrderCommand request,
        CancellationToken cancellationToken)
    {
        var orderId = OrderId.Create(request.OrderId);

        var order = await orderRepository.GetByIdAsync(
            orderId,
            cancellationToken) ?? throw new OrderNotFoundException(
                request.OrderId);
        order.Pay();

        await unitOfWork.SaveChangesAsync(
            cancellationToken);
    }
}