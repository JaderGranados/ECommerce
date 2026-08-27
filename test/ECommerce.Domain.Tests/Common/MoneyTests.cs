using ECommerce.Domain.Common;

namespace ECommerce.Domain.Tests.Common;

[Collection("MoneyTests")]
public class MoneyTests
{
    [Fact]
    public void Create_WithValidValues_ShouldCreateMoney()
    {
        // Arrange
        const decimal amount = 100m;
        const string currency = "USD";

        // Act
        var money = Money.Create(amount, currency);

        // Assert
        Assert.Equal(amount, money.Amount);
        Assert.Equal(currency, money.Currency);
    }

    [Fact]
    public void Create_WithLowercaseCurrency_ShouldNormalizeCurrency()
    {
        // Arrange & Act
        var money = Money.Create(100m, "usd");

        // Assert
        Assert.Equal("USD", money.Currency);
    }

    [Fact]
    public void Create_WithNegativeAmount_ShouldThrow()
    {
        // Arrange, Act & Assert
        Assert.Throws<ArgumentException>(() =>
            Money.Create(-100m, "USD"));
    }

    [Fact]
    public void Create_WithEmptyCurrency_ShouldThrow()
    {
        // Arrange, Act & Assert
        Assert.Throws<ArgumentException>(() =>
            Money.Create(100m, ""));
    }

    [Fact]
    public void EqualMoney_ShouldBeEqual()
    {
        // Arrange
        var first = Money.Create(100m, "USD");
        var second = Money.Create(100m, "USD");

        // Act & Assert
        Assert.Equal(first, second);
    }

    [Fact]
    public void DifferentAmounts_ShouldNotBeEqual()
    {
        // Arrange
        var first = Money.Create(100m, "USD");
        var second = Money.Create(200m, "USD");

        // Act & Assert
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void DifferentCurrencies_ShouldNotBeEqual()
    {
        // Arrange
        var usd = Money.Create(100m, "USD");
        var eur = Money.Create(100m, "EUR");

        // Act & Assert
        Assert.NotEqual(usd, eur);
    }

    [Fact]
    public void Add_ShouldReturnCombinedAmount()
    {
        // Arrange
        var first = Money.Create(100m, "USD");
        var second = Money.Create(50m, "USD");

        // Act
        var result = first.Add(second);

        // Assert
        Assert.Equal(150m, result.Amount);
        Assert.Equal("USD", result.Currency);
    }

    [Fact]
    public void Add_ShouldNotModifyOriginalMoney()
    {
        // Arrange
        var first = Money.Create(100m, "USD");
        var second = Money.Create(50m, "USD");

        // Act
        var result = first.Add(second);

        // Assert
        Assert.Equal(100m, first.Amount);
        Assert.Equal(50m, second.Amount);
        Assert.Equal(150m, result.Amount);
    }

    [Fact]
    public void Subtract_ShouldReturnDifference()
    {
        // Arrange
        var first = Money.Create(100m, "USD");
        var second = Money.Create(40m, "USD");

        // Act
        var result = first.Subtract(second);

        // Assert
        Assert.Equal(60m, result.Amount);
        Assert.Equal("USD", result.Currency);
    }

    [Fact]
    public void Subtract_ResultingInNegativeAmount_ShouldThrow()
    {
        // Arrange
        var first = Money.Create(40m, "USD");
        var second = Money.Create(100m, "USD");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            first.Subtract(second));
    }

    [Fact]
    public void Subtract_WithDifferentCurrencies_ShouldThrow()
    {
        // Arrange
        var usd = Money.Create(100m, "USD");
        var eur = Money.Create(40m, "EUR");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            usd.Subtract(eur));
    }

    [Fact]
    public void Multiply_ShouldMultiplyAmount()
    {
        // Arrange
        var price = Money.Create(100m, "USD");

        // Act
        var result = price.Multiply(3);

        // Assert
        Assert.Equal(300m, result.Amount);
        Assert.Equal("USD", result.Currency);
    }

    [Fact]
    public void Multiply_ShouldNotModifyOriginalMoney()
    {
        // Arrange
        var price = Money.Create(100m, "USD");

        // Act
        var result = price.Multiply(3);

        // Assert
        Assert.Equal(100m, price.Amount);
        Assert.Equal(300m, result.Amount);
    }

    [Fact]
    public void Multiply_WithNegativeQuantity_ShouldThrow()
    {
        // Arrange
        var price = Money.Create(100m, "USD");

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            price.Multiply(-1));
    }
}