using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.UnitTests.Shipments.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void Constructor_ValidAmount_ShouldCreateMoney()
    {
        var money = new Money(25.50m);

        Assert.Equal(25.50m, money.Amount);
        Assert.Equal("PLN", money.Currency);
    }

    [Fact]
    public void Constructor_NegativeAmount_ShouldThrowException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Money(-1m));
    }

    [Fact]
    public void Constructor_ZeroAmount_ShouldCreateMoney()
    {
        var money = new Money(0m);

        Assert.Equal(0m, money.Amount);
    }

    [Theory]
    [InlineData(20.004, 20.00)]
    [InlineData(20.005, 20.01)]
    [InlineData(20.006, 20.01)]
    public void Constructor_ShouldRoundAmount(
        decimal amount, decimal expectedAmount)
    {
        var money = new Money(amount);

        Assert.Equal(expectedAmount, money.Amount);
    }

    [Fact]
    public void Money_WithSameAmount_ShouldBeEqual()
    {
        var first = new Money(20m);
        var second = new Money(20m);

        Assert.Equal(first, second);
    }
}