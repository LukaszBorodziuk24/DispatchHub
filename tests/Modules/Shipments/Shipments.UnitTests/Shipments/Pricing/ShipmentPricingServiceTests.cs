using Shipments.Domain.Shipments.Enums;
using Shipments.Domain.Shipments.Pricing;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.UnitTests.Shipments.Pricing;

public class ShipmentPricingServiceTests
{
    [Theory]
    [InlineData(DeliveryType.Standard, 20)]
    [InlineData(DeliveryType.Express, 30)]
    public void CalculatePrice_ShouldSelectCorrectStrategy(
        DeliveryType deliveryType,
        decimal expectedPrice)
    {
        var service = new ShipmentPricingService(
            new IPricingStrategy[]
            {
                new StandardPricingStrategy(),
                new ExpressPricingStrategy()
            });

        var weight = new Weight(5m);
        var dimensions = new Dimensions(20m, 30m, 40m);

        var price = service.CalculatePrice(
            deliveryType, weight, dimensions);

        Assert.Equal(expectedPrice, price.Amount);
    }

    [Fact]
    public void CalculatePrice_MissingStrategy_ShouldThrowException()
    {
        var service = new ShipmentPricingService(
            new IPricingStrategy[]
            {
                new StandardPricingStrategy()
            });

        var weight = new Weight(5m);
        var dimensions = new Dimensions(20m, 30m, 40m);

        Assert.Throws<InvalidOperationException>(() =>
            service.CalculatePrice(
                DeliveryType.Express, weight, dimensions));
    }

    [Fact]
    public void CalculatePrice_DuplicateStrategies_ShouldThrowException()
    {
        var service = new ShipmentPricingService(
            new IPricingStrategy[]
            {
                new StandardPricingStrategy(),
                new StandardPricingStrategy()
            });

        var weight = new Weight(5m);
        var dimensions = new Dimensions(20m, 30m, 40m);

        Assert.Throws<InvalidOperationException>(() =>
            service.CalculatePrice(
                DeliveryType.Standard, weight, dimensions));
    }
}