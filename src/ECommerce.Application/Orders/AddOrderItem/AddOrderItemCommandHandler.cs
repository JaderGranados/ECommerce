using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Persistence;
using ECommerce.Domain.Orders;
using MediatR;

namespace ECommerce.Application.Orders.AddOrderItem;

public sealed class AddOrderItemCommandHandler(
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddOrderItemCommand>
{
    public async Task Handle(
        AddOrderItemCommand request,
        CancellationToken cancellationToken)
    {
        var orderId = OrderId.Create(request.OrderId);

        var order = await orderRepository.GetByIdAsync(
            orderId,
            cancellationToken) ?? throw new OrderNotFoundException(request.OrderId);

        if (order.Currency != request.Currency)
        {
            throw new InvalidOrderCurrencyException(
                order.Id.Value,
                order.Currency,
                request.Currency);
        }
        order.AddItem(
            request.ProductId,
            request.ProductName,
            request.UnitPrice,
            request.Quantity);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);
    }
}