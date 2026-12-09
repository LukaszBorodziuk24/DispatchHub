using Microsoft.EntityFrameworkCore;
using Shipments.Domain.Shipments;
using Shipments.Domain.Shipments.Enums;
using Shipments.Domain.Shipments.ValueObjects;
using Shipments.Infrastructure.Repositories;
using Shipments.IntegrationTests.Fixtures;

namespace Shipments.IntegrationTests.Repositories;

public class ShipmentRepositoryTests(SqlServerFixture fixture)
    : IClassFixture<SqlServerFixture>
{
    private static Shipment CreateShipment(
        string trackingNumber = "DH123456789012")
    {
        var sender = new ShipmentContact(
            "Jan",
            "Kowalski",
            "123456789",
            new Address(
                "Lubelska", "15", null, "Lublin", "20-001"));

        var recipient = new ShipmentContact(
            "Adam",
            "Nowak",
            "987654321",
            new Address(
                "Marszałkowska", "25", "4", "Warszawa", "00-001"));

        return new Shipment(
            Guid.NewGuid(),
            sender,
            recipient,
            new Weight(5m),
            new Dimensions(30m, 20m, 10m),
            DeliveryType.Express,
            new TrackingNumber(trackingNumber),
            new Money(30m));
    }

    [Fact]
    public async Task AddAsync_ShouldPersistShipment()
    {
        var shipment = CreateShipment("DH000000000001");

        await using (var context = fixture.CreateDbContext())
        {
            var repository = new ShipmentRepository(context);

            await repository.AddAsync(
                shipment, CancellationToken.None);
        }

        await using var readContext = fixture.CreateDbContext();

        var persistedShipment = await readContext.Shipments
            .SingleAsync(x => x.Id == shipment.Id);

        Assert.Equal(shipment.Id, persistedShipment.Id);
        Assert.Equal(shipment.Status, persistedShipment.Status);
        Assert.Equal(shipment.DeliveryType, persistedShipment.DeliveryType);
        Assert.Equal(shipment.TrackingNumber, persistedShipment.TrackingNumber);
        Assert.Equal(shipment.Price, persistedShipment.Price);
    }

    [Fact]
    public async Task AddAsync_ShouldPersistValueObjectsCorrectly()
    {
        var shipment = CreateShipment("DH000000000002");

        await using (var context = fixture.CreateDbContext())
        {
            var repository = new ShipmentRepository(context);

            await repository.AddAsync(
                shipment, CancellationToken.None);
        }

        await using var readContext = fixture.CreateDbContext();

        var persistedShipment = await readContext.Shipments
            .SingleAsync(x => x.Id == shipment.Id);

        Assert.Equal(shipment.Sender, persistedShipment.Sender);
        Assert.Equal(shipment.Recipient, persistedShipment.Recipient);
        Assert.Equal(shipment.Weight, persistedShipment.Weight);
        Assert.Equal(shipment.Dimensions, persistedShipment.Dimensions);
        Assert.Equal(shipment.Price, persistedShipment.Price);
        Assert.Equal(shipment.TrackingNumber, persistedShipment.TrackingNumber);
    }

    [Fact]
    public async Task AddAsync_ShouldPersistNullableApartmentNumber()
    {
        var shipment = CreateShipment("DH000000000003");

        await using (var context = fixture.CreateDbContext())
        {
            var repository = new ShipmentRepository(context);

            await repository.AddAsync(
                shipment, CancellationToken.None);
        }

        await using var readContext = fixture.CreateDbContext();

        var persistedShipment = await readContext.Shipments
            .SingleAsync(x => x.Id == shipment.Id);

        Assert.Null(persistedShipment.Sender.Address.ApartmentNumber);
        Assert.Equal("4", persistedShipment.Recipient.Address.ApartmentNumber);
    }

    [Fact]
    public async Task AddAsync_WithDuplicateTrackingNumber_ShouldThrow()
    {
        const string trackingNumber = "DH000000000004";

        var firstShipment = CreateShipment(trackingNumber);
        var secondShipment = CreateShipment(trackingNumber);

        await using (var context = fixture.CreateDbContext())
        {
            var repository = new ShipmentRepository(context);

            await repository.AddAsync(
                firstShipment, CancellationToken.None);
        }

        await using (var context = fixture.CreateDbContext())
        {
            var repository = new ShipmentRepository(context);

            await Assert.ThrowsAsync<DbUpdateException>(
                () => repository.AddAsync(
                    secondShipment, CancellationToken.None));
        }

        await using var readContext = fixture.CreateDbContext();

        var persistedShipment = await readContext.Shipments
            .SingleAsync(x => x.Id == firstShipment.Id);

        Assert.Equal(trackingNumber, persistedShipment.TrackingNumber.Value);

        Assert.False(await readContext.Shipments
            .AnyAsync(x => x.Id == secondShipment.Id));
    }

    [Fact]
    public async Task AddAsync_WithDuplicateId_ShouldThrow()
    {
        var firstShipment = CreateShipment("DH000000000005");

        var secondShipment = new Shipment(
            firstShipment.Id,
            firstShipment.Sender,
            firstShipment.Recipient,
            firstShipment.Weight,
            firstShipment.Dimensions,
            firstShipment.DeliveryType,
            new TrackingNumber("DH000000000006"),
            firstShipment.Price);

        await using (var context = fixture.CreateDbContext())
        {
            var repository = new ShipmentRepository(context);

            await repository.AddAsync(
                firstShipment, CancellationToken.None);
        }

        await using var secondContext = fixture.CreateDbContext();

        var secondRepository = new ShipmentRepository(secondContext);

        await Assert.ThrowsAsync<DbUpdateException>(
            () => secondRepository.AddAsync(
                secondShipment, CancellationToken.None));
    }
}