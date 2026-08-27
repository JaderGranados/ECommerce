namespace ECommerce.Domain.Common;

public sealed record Money : ValueObject
{
    public decimal Amount { get; }

    public string Currency { get; }

    private Money(
        decimal amount,
        string currency)
    {
        Amount = amount;
        Currency = currency.ToUpperInvariant();
    }

    public static Money Create(
        decimal amount,
        string currency)
    {
        if (amount < 0)
        {
            throw new ArgumentException(
                "Amount cannot be negative.",
                nameof(amount));
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException(
                "Currency is required.",
                nameof(currency));
        }

        return new Money(
            amount,
            currency.ToUpperInvariant());
    }

    public Money Add(Money other)
    {
        EnsureSameCurrency(other);

        return Create(
            Amount + other.Amount,
            Currency);
    }

    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);

        var result = Amount - other.Amount;

        if (result < 0)
        {
            throw new InvalidOperationException(
                "Money cannot become negative.");
        }

        return Create(
            result,
            Currency);
    }

    public Money Multiply(int quantity)
    {
        if (quantity < 0)
        {
            throw new ArgumentException(
                "Quantity cannot be negative.",
                nameof(quantity));
        }

        return Create(
            Amount * quantity,
            Currency);
    }

    private void EnsureSameCurrency(Money other)
    {
        if (Currency != other.Currency)
        {
            throw new InvalidOperationException(
                "Money values must use the same currency.");
        }
    }
}