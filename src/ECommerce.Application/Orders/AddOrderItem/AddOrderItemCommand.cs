using MediatR;

namespace ECommerce.Application.Orders.AddOrderItem;

public sealed record AddOrderItemCommand(
    Guid OrderId,
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    string Currency,
    int Quantity) : IRequest
{
    public Guid OrderId { get; set; } = OrderId;
}