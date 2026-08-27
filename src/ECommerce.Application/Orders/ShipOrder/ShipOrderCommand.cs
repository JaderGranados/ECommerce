using MediatR;

namespace ECommerce.Application.Orders.ShipOrder;

public sealed record ShipOrderCommand(
    Guid OrderId) : IRequest;