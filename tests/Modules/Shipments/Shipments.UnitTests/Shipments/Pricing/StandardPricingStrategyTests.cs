using Shipments.Domain.Shipments.Pricing;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.UnitTests.Shipments.Pricing;

public class StandardPricingStrategyTests
{
    [Fact]
    public void Calculate_StandardShipment_ShouldReturnCorrectPrice()
    {
        var strategy = new StandardPricingStrategy();
        var weight = new Weight(5m);
        var dimensions = new Dimensions(20m, 30m, 40m);

        var price = strategy.Calculate(weight, dimensions);

        Assert.Equal(20m, price.Amount);
        Assert.Equal("PLN", price.Currency);
    }

    [Fact]
    public void Calculate_OversizedShipment_ShouldApplyDimensionSurcharge()
    {
        var strategy = new StandardPricingStrategy();
        var weight = new Weight(5m);
        var dimensions = new Dimensions(70m, 30m, 40m);

        var price = strategy.Calculate(weight, dimensions);

        Assert.Equal(30m, price.Amount);
    }

    [Theory]
    [InlineData(60, 60, 60, 20)]
    [InlineData(60.01, 30, 40, 30)]
    [InlineData(70, 80, 90, 30)]
    [InlineData(20, 70, 40, 30)]
    [InlineData(20, 30, 70, 30)]
    public void Calculate_VariousDimensions_ShouldReturnCorrectPrice(
        decimal length,
        decimal width,
        decimal height,
        decimal expectedPrice)
    {
        var strategy = new StandardPricingStrategy();
        var weight = new Weight(5m);
        var dimensions = new Dimensions(length, width, height);

        var price = strategy.Calculate(weight, dimensions);

        Assert.Equal(expectedPrice, price.Amount);
    }

    [Fact]
    public void Calculate_FractionalPrice_ShouldRoundAwayFromZero()
    {
        var strategy = new StandardPricingStrategy();
        var weight = new Weight(5.0025m);
        var dimensions = new Dimensions(20m, 30m, 40m);

        var price = strategy.Calculate(weight, dimensions);

        Assert.Equal(20.01m, price.Amount);
    }
}