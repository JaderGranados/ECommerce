namespace ECommerce.Application.Orders.GetOrderById.Dtos;

public sealed record OrderResponse(
    Guid Id,
    Guid CustomerId,
    string Status,
    string Currency,
    decimal SubTotal,
    IReadOnlyCollection<OrderItemResponse> Items,
    OrderAddressResponse? ShippingAddress);