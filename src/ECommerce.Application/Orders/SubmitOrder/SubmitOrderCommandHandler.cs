using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Persistence;
using ECommerce.Domain.Orders;
using MediatR;

namespace ECommerce.Application.Orders.SubmitOrder;

public sealed class SubmitOrderCommandHandler(
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitOrderCommand>
{
    public async Task Handle(
        SubmitOrderCommand request,
        CancellationToken cancellationToken)
    {
        var orderId = new OrderId(request.OrderId);

        var order = await orderRepository.GetByIdAsync(
            orderId,
            cancellationToken) ?? throw new OrderNotFoundException(request.OrderId);
        order.Submit();

        await unitOfWork.SaveChangesAsync(
            cancellationToken);
    }
}