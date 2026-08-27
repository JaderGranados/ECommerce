namespace ECommerce.Domain.Common;

public sealed record Address(
    string Street,
    string City,
    string State,
    string ZipCode,
    string Country);