using MediatR;

namespace ECommerce.Application.Orders.SetShippingAddress;

public sealed record SetShippingAddressCommand(
    Guid OrderId,
    string Street,
    string City,
    string State,
    string PostalCode,
    string Country) : IRequest
{
    public Guid OrderId { get; set; } = OrderId;
}