using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Common.Persistence;
using ECommerce.Application.Orders.GetOrderById.Dtos;
using ECommerce.Domain.Orders;
using MediatR;

namespace ECommerce.Application.Orders.GetOrderById;

public sealed class GetOrderByIdQueryHandler(
    IOrderRepository orderRepository)
    : IRequestHandler<GetOrderByIdQuery, OrderResponse>
{
    public async Task<OrderResponse> Handle(
        GetOrderByIdQuery request,
        CancellationToken cancellationToken)
    {
        var orderId = OrderId.Create(request.OrderId);

        var order = await orderRepository.GetByIdAsync(
            orderId,
            cancellationToken) ?? throw new OrderNotFoundException(request.OrderId);
        return new OrderResponse(
            order.Id.Value,
            order.CustomerId,
            order.Status.ToString(),
            order.Currency,
            order.SubTotal.Amount,
            [.. order.Items
                .Select(item => new OrderItemResponse(
                    item.Id.Value,
                    item.ProductId,
                    item.ProductName,
                    item.UnitPrice.Amount,
                    item.Quantity,
                    item.Total.Amount))],
            order.ShippingAddress is not null ? new OrderAddressResponse(
                order.ShippingAddress.Street,
                order.ShippingAddress.City,
                order.ShippingAddress.State,
                order.ShippingAddress.ZipCode,
                order.ShippingAddress.Country) : null);
    }
}