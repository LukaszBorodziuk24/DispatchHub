using Microsoft.EntityFrameworkCore;
using Shipments.Application.Shipments.Queries.GetShipmentById;
using Shipments.Application.Shipments.Queries.GetShipments;
using Shipments.Domain.Shipments;
using Shipments.Domain.Shipments.Enums;
using Shipments.Domain.Shipments.ValueObjects;
using Shipments.Infrastructure.Repositories;
using Shipments.IntegrationTests.Fixtures;

namespace Shipments.IntegrationTests.Repositories;

public sealed class ShipmentReadRepositoryTests(
    SqlServerFixture fixture) : IClassFixture<SqlServerFixture>
{
    private static Shipment CreateShipment(
        string trackingNumber,
        DeliveryType deliveryType = DeliveryType.Standard,
        decimal weight = 5m,
        decimal price = 20m,
        bool cancelled = false)
    {
        var sender = new ShipmentContact(
            "Jan", "Kowalski", "123456789",
            new Address("Lubelska", "15", null, "Lublin", "20-001"));

        var recipient = new ShipmentContact(
            "Adam", "Nowak", "987654321",
            new Address("Warszawska", "10", "5", "Warszawa", "00-001"));

        var shipment = new Shipment(
            Guid.NewGuid(),
            sender,
            recipient,
            new Weight(weight),
            new Dimensions(10, 20, 30),
            deliveryType,
            new TrackingNumber(trackingNumber),
            new Money(price));

        if (cancelled)
            shipment.Cancel();

        return shipment;
    }

    private async Task SeedAsync(params Shipment[] shipments)
    {
        await using var context = fixture.CreateDbContext();

        await context.Shipments.ExecuteDeleteAsync();

        context.Shipments.AddRange(shipments);

        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task GetByIdAsync_WhenShipmentExists_ShouldReturnDetails()
    {
        var shipment = CreateShipment("DH000000000001");

        await SeedAsync(shipment);

        await using var context = fixture.CreateDbContext();
        var repository = new ShipmentReadRepository(context);

        var result = await repository.GetByIdAsync(
            new GetShipmentByIdQuery(shipment.Id),
            CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(shipment.Id, result.Id);
        Assert.Equal(shipment.TrackingNumber.Value, result.TrackingNumber);
        Assert.Equal(shipment.Status, result.Status);
        Assert.Equal(shipment.DeliveryType, result.DeliveryType);
        Assert.Equal(shipment.Weight.Kilograms, result.Weight);
        Assert.Equal(shipment.Price.Amount, result.Price);
        Assert.Equal(shipment.Price.Currency, result.Currency);

        Assert.Equal(shipment.Dimensions.Length, result.Length);
        Assert.Equal(shipment.Dimensions.Width, result.Width);
        Assert.Equal(shipment.Dimensions.Height, result.Height);

        Assert.Equal("Jan", result.Sender.FirstName);
        Assert.Equal("Kowalski", result.Sender.LastName);
        Assert.Equal("123456789", result.Sender.PhoneNumber);
        Assert.Equal("Lubelska", result.Sender.Address.Street);
        Assert.Equal("15", result.Sender.Address.BuildingNumber);
        Assert.Equal("Lublin", result.Sender.Address.City);
        Assert.Equal("20-001", result.Sender.Address.PostalCode);
        Assert.Null(result.Sender.Address.ApartmentNumber);

        Assert.Equal("Adam", result.Recipient.FirstName);
        Assert.Equal("Nowak", result.Recipient.LastName);
        Assert.Equal("987654321", result.Recipient.PhoneNumber);
        Assert.Equal("Warszawska", result.Recipient.Address.Street);
        Assert.Equal("10", result.Recipient.Address.BuildingNumber);
        Assert.Equal("5", result.Recipient.Address.ApartmentNumber);
        Assert.Equal("Warszawa", result.Recipient.Address.City);
        Assert.Equal("00-001", result.Recipient.Address.PostalCode);
    }

    [Fact]
    public async Task GetByIdAsync_WhenShipmentDoesNotExist_ShouldReturnNull()
    {
        await SeedAsync(CreateShipment("DH000000000001"));

        await using var context = fixture.CreateDbContext();
        var repository = new ShipmentReadRepository(context);

        var result = await repository.GetByIdAsync(
            new GetShipmentByIdQuery(Guid.NewGuid()),
            CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_WithoutFilters_ShouldReturnAllShipments()
    {
        var first = CreateShipment("DH000000000001");
        var second = CreateShipment("DH000000000002");

        await SeedAsync(first, second);

        await using var context = fixture.CreateDbContext();
        var repository = new ShipmentReadRepository(context);

        var result = await repository.GetAllAsync(
            new GetShipmentsQuery(),
            CancellationToken.None);

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(20, result.PageSize);

        var item = Assert.Single(result.Items.Where(x => x.Id == first.Id));

        Assert.Equal(first.TrackingNumber.Value, item.TrackingNumber);
        Assert.Equal(first.Status, item.Status);
        Assert.Equal(first.DeliveryType, item.DeliveryType);
        Assert.Equal(first.Weight.Kilograms, item.Weight);
        Assert.Equal(first.Price.Amount, item.Price);
        Assert.Equal(first.Price.Currency, item.Currency);
    }

    [Fact]
    public async Task GetAllAsync_WithStatusFilter_ShouldReturnMatchingShipments()
    {
        var created = CreateShipment("DH000000000001");
        var cancelled = CreateShipment(
            "DH000000000002", cancelled: true);

        await SeedAsync(created, cancelled);

        await using var context = fixture.CreateDbContext();
        var repository = new ShipmentReadRepository(context);

        var result = await repository.GetAllAsync(
            new GetShipmentsQuery(Status: Status.Cancelled),
            CancellationToken.None);

        Assert.Equal(1, result.TotalCount);
        Assert.Equal(cancelled.Id, Assert.Single(result.Items).Id);
    }

    [Fact]
    public async Task GetAllAsync_WithDeliveryTypeFilter_ShouldReturnMatchingShipments()
    {
        var standard = CreateShipment("DH000000000001");
        var express = CreateShipment(
            "DH000000000002", DeliveryType.Express);

        await SeedAsync(standard, express);

        await using var context = fixture.CreateDbContext();
        var repository = new ShipmentReadRepository(context);

        var result = await repository.GetAllAsync(
            new GetShipmentsQuery(DeliveryType: DeliveryType.Express),
            CancellationToken.None);

        Assert.Equal(1, result.TotalCount);
        Assert.Equal(express.Id, Assert.Single(result.Items).Id);
    }

    [Fact]
    public async Task GetAllAsync_WithTrackingNumberFilter_ShouldReturnMatchingShipment()
    {
        var first = CreateShipment("DH000000000001");
        var second = CreateShipment("DH000000000002");

        await SeedAsync(first, second);

        await using var context = fixture.CreateDbContext();
        var repository = new ShipmentReadRepository(context);

        var result = await repository.GetAllAsync(
            new GetShipmentsQuery(TrackingNumber: "DH000000000002"),
            CancellationToken.None);

        Assert.Equal(1, result.TotalCount);
        Assert.Equal(second.Id, Assert.Single(result.Items).Id);
    }

    [Fact]
    public async Task GetAllAsync_WithMultipleFilters_ShouldCombineConditions()
    {
        var first = CreateShipment("DH000000000001");

        var second = CreateShipment(
            "DH000000000002", DeliveryType.Express);

        var third = CreateShipment(
            "DH000000000003",
            DeliveryType.Express,
            cancelled: true);

        await SeedAsync(first, second, third);

        await using var context = fixture.CreateDbContext();
        var repository = new ShipmentReadRepository(context);

        var result = await repository.GetAllAsync(
            new GetShipmentsQuery(
                Status: Status.Created,
                DeliveryType: DeliveryType.Express),
            CancellationToken.None);

        Assert.Equal(1, result.TotalCount);
        Assert.Equal(second.Id, Assert.Single(result.Items).Id);
    }

    [Theory]
    [InlineData(SortDirection.Ascending)]
    [InlineData(SortDirection.Descending)]
    public async Task GetAllAsync_WithPriceSorting_ShouldReturnOrderedShipments(
        SortDirection direction)
    {
        await SeedAsync(
            CreateShipment("DH000000000001", price: 30m),
            CreateShipment("DH000000000002", price: 10m),
            CreateShipment("DH000000000003", price: 20m));

        await using var context = fixture.CreateDbContext();
        var repository = new ShipmentReadRepository(context);

        var result = await repository.GetAllAsync(
            new GetShipmentsQuery(
                SortBy: ShipmentSortBy.Price,
                SortDirection: direction),
            CancellationToken.None);

        var expected = direction == SortDirection.Ascending
            ? new[] { 10m, 20m, 30m }
            : new[] { 30m, 20m, 10m };

        Assert.Equal(expected, result.Items.Select(x => x.Price));
    }

    [Theory]
    [InlineData(SortDirection.Ascending)]
    [InlineData(SortDirection.Descending)]
    public async Task GetAllAsync_WithWeightSorting_ShouldReturnOrderedShipments(
        SortDirection direction)
    {
        await SeedAsync(
            CreateShipment("DH000000000001", weight: 15m),
            CreateShipment("DH000000000002", weight: 5m),
            CreateShipment("DH000000000003", weight: 10m));

        await using var context = fixture.CreateDbContext();
        var repository = new ShipmentReadRepository(context);

        var result = await repository.GetAllAsync(
            new GetShipmentsQuery(
                SortBy: ShipmentSortBy.Weight,
                SortDirection: direction),
            CancellationToken.None);

        var expected = direction == SortDirection.Ascending
            ? new[] { 5m, 10m, 15m }
            : new[] { 15m, 10m, 5m };

        Assert.Equal(expected, result.Items.Select(x => x.Weight));
    }

    [Theory]
    [InlineData(SortDirection.Ascending)]
    [InlineData(SortDirection.Descending)]
    public async Task GetAllAsync_WithIdSorting_ShouldReturnOrderedShipments(
        SortDirection direction)
    {
        await SeedAsync(
            CreateShipment("DH000000000001"),
            CreateShipment("DH000000000002"),
            CreateShipment("DH000000000003"));

        await using var context = fixture.CreateDbContext();
        var repository = new ShipmentReadRepository(context);

        var expected = direction == SortDirection.Ascending
            ? await context.Shipments.OrderBy(x => x.Id)
                .Select(x => x.Id).ToListAsync()
            : await context.Shipments.OrderByDescending(x => x.Id)
                .Select(x => x.Id).ToListAsync();

        var result = await repository.GetAllAsync(
            new GetShipmentsQuery(
                SortBy: ShipmentSortBy.Id,
                SortDirection: direction),
            CancellationToken.None);

        Assert.Equal(expected, result.Items.Select(x => x.Id));
    }

    [Fact]
    public async Task GetAllAsync_WithPagination_ShouldReturnRequestedPage()
    {
        await SeedAsync(
            CreateShipment("DH000000000001", price: 10m),
            CreateShipment("DH000000000002", price: 20m),
            CreateShipment("DH000000000003", price: 30m),
            CreateShipment("DH000000000004", price: 40m),
            CreateShipment("DH000000000005", price: 50m));

        await using var context = fixture.CreateDbContext();
        var repository = new ShipmentReadRepository(context);

        var result = await repository.GetAllAsync(
            new GetShipmentsQuery(
                SortBy: ShipmentSortBy.Price,
                PageNumber: 2,
                PageSize: 2),
            CancellationToken.None);

        Assert.Equal(5, result.TotalCount);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(2, result.PageNumber);
        Assert.Equal(2, result.PageSize);

        Assert.Equal(
            new[] { 30m, 40m },
            result.Items.Select(x => x.Price));
    }

    [Fact]
    public async Task GetAllAsync_WithFilteringAndPagination_ShouldReturnFilteredTotalCount()
    {
        await SeedAsync(
            CreateShipment("DH000000000001", DeliveryType.Express),
            CreateShipment("DH000000000002", DeliveryType.Express),
            CreateShipment("DH000000000003", DeliveryType.Express),
            CreateShipment("DH000000000004", DeliveryType.Standard));

        await using var context = fixture.CreateDbContext();
        var repository = new ShipmentReadRepository(context);

        var result = await repository.GetAllAsync(
            new GetShipmentsQuery(
                DeliveryType: DeliveryType.Express,
                PageNumber: 1,
                PageSize: 2),
            CancellationToken.None);

        Assert.Equal(3, result.TotalCount);
        Assert.Equal(2, result.Items.Count);

        Assert.All(result.Items,
            item => Assert.Equal(DeliveryType.Express, item.DeliveryType));
    }

    [Fact]
    public async Task GetAllAsync_WithEqualPrices_ShouldUseIdAsTieBreaker()
    {
        await SeedAsync(
            CreateShipment("DH000000000001", price: 20m),
            CreateShipment("DH000000000002", price: 20m),
            CreateShipment("DH000000000003", price: 20m));

        await using var context = fixture.CreateDbContext();
        var repository = new ShipmentReadRepository(context);

        var expected = await context.Shipments
            .OrderBy(x => x.Id)
            .Select(x => x.Id)
            .ToListAsync();

        var result = await repository.GetAllAsync(
            new GetShipmentsQuery(SortBy: ShipmentSortBy.Price),
            CancellationToken.None);

        Assert.Equal(expected, result.Items.Select(x => x.Id));
    }

    [Fact]
    public async Task GetAllAsync_WhenNoShipmentsMatch_ShouldReturnEmptyResult()
    {
        await SeedAsync(CreateShipment("DH000000000001"));

        await using var context = fixture.CreateDbContext();
        var repository = new ShipmentReadRepository(context);

        var result = await repository.GetAllAsync(
            new GetShipmentsQuery(Status: Status.Cancelled),
            CancellationToken.None);

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
    }

    [Fact]
    public async Task GetAllAsync_WhenPageExceedsAvailableItems_ShouldReturnEmptyPage()
    {
        await SeedAsync(CreateShipment("DH000000000001"));

        await using var context = fixture.CreateDbContext();
        var repository = new ShipmentReadRepository(context);

        var result = await repository.GetAllAsync(
            new GetShipmentsQuery(PageNumber: 2, PageSize: 20),
            CancellationToken.None);

        Assert.Empty(result.Items);
        Assert.Equal(1, result.TotalCount);
        Assert.Equal(2, result.PageNumber);
        Assert.Equal(20, result.PageSize);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldNotTrackEntities()
    {
        var shipment = CreateShipment("DH000000000001");

        await SeedAsync(shipment);

        await using var context = fixture.CreateDbContext();
        var repository = new ShipmentReadRepository(context);

        await repository.GetByIdAsync(
            new GetShipmentByIdQuery(shipment.Id),
            CancellationToken.None);

        Assert.Empty(context.ChangeTracker.Entries());
    }

    [Fact]
    public async Task GetAllAsync_ShouldNotTrackEntities()
    {
        await SeedAsync(CreateShipment("DH000000000001"));

        await using var context = fixture.CreateDbContext();
        var repository = new ShipmentReadRepository(context);

        await repository.GetAllAsync(
            new GetShipmentsQuery(),
            CancellationToken.None);

        Assert.Empty(context.ChangeTracker.Entries());
    }
}