namespace ECommerce.Application.Common.Exceptions;

public sealed class InvalidOrderCurrencyException(Guid orderId, string currency, string requestCurrency)
    : Exception($"Order '{orderId}' has currency '{currency}', but request has currency '{requestCurrency}'.")
{
    public Guid OrderId { get; } = orderId;
    public string Currency { get; } = currency;
    public string RequestCurrency { get; } = requestCurrency;
}