namespace ECommerce.Application.Orders.GetOrderById.Dtos;

public sealed record OrderAddressResponse(
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country);