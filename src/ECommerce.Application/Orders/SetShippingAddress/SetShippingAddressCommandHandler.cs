using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Persistence;
using ECommerce.Domain.Orders;
using MediatR;

namespace ECommerce.Application.Orders.SetShippingAddress;

public sealed class SetShippingAddressCommandHandler(
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SetShippingAddressCommand>
{
    public async Task Handle(
        SetShippingAddressCommand request,
        CancellationToken cancellationToken)
    {
        var orderId = OrderId.Create(request.OrderId);

        var order = await orderRepository.GetByIdAsync(
            orderId,
            cancellationToken) ?? throw new OrderNotFoundException(request.OrderId);
        
        var address = new Domain.Common.Address(
            request.Street,
            request.City,
            request.State,
            request.PostalCode,
            request.Country);

        order.SetShippingAddress(address);

        await unitOfWork.SaveChangesAsync(
            cancellationToken);
    }
}