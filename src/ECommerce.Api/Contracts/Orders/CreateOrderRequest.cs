namespace ECommerce.Api.Contracts.Orders;

public sealed record CreateOrderRequest(
    Guid CustomerId,
    string Currency,
    IReadOnlyCollection<CreateOrderItemRequest> Items);