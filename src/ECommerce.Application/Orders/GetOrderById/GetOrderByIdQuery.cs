using ECommerce.Application.Orders.GetOrderById.Dtos;
using MediatR;

namespace ECommerce.Application.Orders.GetOrderById;

public sealed record GetOrderByIdQuery(
    Guid OrderId) : IRequest<OrderResponse>;