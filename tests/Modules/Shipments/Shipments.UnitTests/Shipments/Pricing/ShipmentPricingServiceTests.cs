using Shipments.Domain.Shipments;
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

        var shipment = CreateShipment(deliveryType);

        var price = service.CalculatePrice(shipment);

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

        var shipment = CreateShipment(DeliveryType.Express);

        Assert.Throws<InvalidOperationException>(
            () => service.CalculatePrice(shipment));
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

        var shipment = CreateShipment(DeliveryType.Standard);

        Assert.Throws<InvalidOperationException>(
            () => service.CalculatePrice(shipment));
    }

    private static Shipment CreateShipment(DeliveryType deliveryType)
    {
        var address = new Address(
            "Testowa", "10", null, "Warszawa", "00-001");

        var sender = new ShipmentContact(
            "Jan", "Kowalski", "123456789", address);

        var recipient = new ShipmentContact(
            "Adam", "Nowak", "987654321", address);

        return new Shipment(
            Guid.NewGuid(),
            sender,
            recipient,
            new Weight(5m),
            new Dimensions(20m, 30m, 40m),
            deliveryType);
    }
}