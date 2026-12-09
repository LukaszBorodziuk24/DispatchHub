using Shipments.Domain.Shipments;
using Shipments.Domain.Shipments.Enums;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.UnitTests.Shipments;

public class ShipmentTests
{
    private static ShipmentContact CreateContact()
    {
        var address = new Address(
            "Lubelska", "15", null, "Chełm", "22-100");

        return new ShipmentContact(
            "Jan", "Kowalski", "123456789", address);
    }

    private static Shipment CreateShipment()
    {
        return new Shipment(
            Guid.NewGuid(),
            CreateContact(),
            CreateContact(),
            new Weight(5),
            new Dimensions(10, 20, 30),
            DeliveryType.Standard,
            new TrackingNumber("DH123456789012"),
            new Money(20m));
    }

    [Fact]
    public void Constructor_WithValidData_ShouldCreateShipment()
    {
        var id = Guid.NewGuid();
        var sender = CreateContact();

        var recipientAddress = new Address(
            "Polna", "10", "5", "Lublin", "20-001");

        var recipient = new ShipmentContact(
            "Adam", "Nowak", "987654321", recipientAddress);

        var weight = new Weight(5);
        var dimensions = new Dimensions(10, 20, 30);
        var deliveryType = DeliveryType.Standard;
        var trackingNumber = new TrackingNumber("DH123456789012");
        var price = new Money(20m);

        var shipment = new Shipment(
            id, sender, recipient, weight, dimensions,
            deliveryType, trackingNumber, price);

        Assert.Equal(id, shipment.Id);
        Assert.Equal(sender, shipment.Sender);
        Assert.Equal(recipient, shipment.Recipient);
        Assert.Equal(weight, shipment.Weight);
        Assert.Equal(dimensions, shipment.Dimensions);
        Assert.Equal(deliveryType, shipment.DeliveryType);
        Assert.Equal(trackingNumber, shipment.TrackingNumber);
        Assert.Equal(price, shipment.Price);
    }

    [Fact]
    public void Constructor_WithValidData_ShouldSetCreatedStatus()
    {
        var shipment = CreateShipment();

        Assert.Equal(Status.Created, shipment.Status);
    }

    [Fact]
    public void Constructor_WithEmptyId_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Shipment(
                Guid.Empty,
                CreateContact(),
                CreateContact(),
                new Weight(5),
                new Dimensions(10, 20, 30),
                DeliveryType.Standard,
                new TrackingNumber("DH123456789012"),
                new Money(20m)));
    }

    [Fact]
    public void Constructor_WithInvalidDeliveryType_ShouldThrowException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Shipment(
                Guid.NewGuid(),
                CreateContact(),
                CreateContact(),
                new Weight(5),
                new Dimensions(10, 20, 30),
                (DeliveryType)999,
                new TrackingNumber("DH123456789012"),
                new Money(20m)));
    }

    [Fact]
    public void Constructor_WithNullSender_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Shipment(
                Guid.NewGuid(),
                null!,
                CreateContact(),
                new Weight(5),
                new Dimensions(10, 20, 30),
                DeliveryType.Standard,
                new TrackingNumber("DH123456789012"),
                new Money(20m)));
    }

    [Fact]
    public void Constructor_WithNullRecipient_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Shipment(
                Guid.NewGuid(),
                CreateContact(),
                null!,
                new Weight(5),
                new Dimensions(10, 20, 30),
                DeliveryType.Standard,
                new TrackingNumber("DH123456789012"),
                new Money(20m)));
    }

    [Fact]
    public void Constructor_WithNullWeight_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Shipment(
                Guid.NewGuid(),
                CreateContact(),
                CreateContact(),
                null!,
                new Dimensions(10, 20, 30),
                DeliveryType.Standard,
                new TrackingNumber("DH123456789012"),
                new Money(20m)));
    }

    [Fact]
    public void Constructor_WithNullDimensions_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Shipment(
                Guid.NewGuid(),
                CreateContact(),
                CreateContact(),
                new Weight(5),
                null!,
                DeliveryType.Standard,
                new TrackingNumber("DH123456789012"),
                new Money(20m)));
    }

    [Fact]
    public void Constructor_WithNullTrackingNumber_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Shipment(
                Guid.NewGuid(),
                CreateContact(),
                CreateContact(),
                new Weight(5),
                new Dimensions(10, 20, 30),
                DeliveryType.Standard,
                null!,
                new Money(20m)));
    }

    [Fact]
    public void Constructor_WithNullPrice_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Shipment(
                Guid.NewGuid(),
                CreateContact(),
                CreateContact(),
                new Weight(5),
                new Dimensions(10, 20, 30),
                DeliveryType.Standard,
                new TrackingNumber("DH123456789012"),
                null!));
    }

    [Fact]
    public void Cancel_WhenStatusIsCreated_ShouldSetCancelledStatus()
    {
        var shipment = CreateShipment();

        shipment.Cancel();

        Assert.Equal(Status.Cancelled, shipment.Status);
    }

    [Fact]
    public void Cancel_WhenStatusIsCancelled_ShouldThrowException()
    {
        var shipment = CreateShipment();
        shipment.Cancel();

        Assert.Throws<InvalidOperationException>(() =>
            shipment.Cancel());

        Assert.Equal(Status.Cancelled, shipment.Status);
    }
}