using MediatR;

namespace ECommerce.Application.Orders.CreateOrder;

public sealed record CreateOrderCommand(
    Guid CustomerId,
    string Currency,
    IEnumerable<CreateOrderItemCommand> Items) : IRequest<Guid>;

public sealed record CreateOrderItemCommand(
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity);