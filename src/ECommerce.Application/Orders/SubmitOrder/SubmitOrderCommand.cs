using MediatR;

namespace ECommerce.Application.Orders.SubmitOrder;

public sealed record SubmitOrderCommand(
    Guid OrderId) : IRequest;