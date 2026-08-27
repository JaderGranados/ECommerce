using MediatR;

namespace ECommerce.Application.Orders.PayOrder;

public sealed record PayOrderCommand(
    Guid OrderId) : IRequest;