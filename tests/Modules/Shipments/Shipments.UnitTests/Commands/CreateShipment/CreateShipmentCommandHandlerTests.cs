using BuildingBlocks.Application.Results;
using NSubstitute;
using Shipments.Application.Shipments.Abstractions;
using Shipments.Application.Shipments.Commands.CreateShipment;
using Shipments.Application.Shipments.Dtos;
using Shipments.Domain.Shipments;
using Shipments.Domain.Shipments.Enums;
using Shipments.Domain.Shipments.Pricing;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.UnitTests.Commands.CreateShipment;

public class CreateShipmentCommandHandlerTests
{
    private readonly IShipmentRepository _repository;
    private readonly ITrackingNumberGenerator _trackingNumberGenerator;
    private readonly CreateShipmentCommandHandler _handler;

    public CreateShipmentCommandHandlerTests()
    {
        _repository = Substitute.For<IShipmentRepository>();
        _trackingNumberGenerator = Substitute.For<ITrackingNumberGenerator>();

        _trackingNumberGenerator.Generate()
            .Returns(new TrackingNumber("DH123456789012"));

        var pricingService = new ShipmentPricingService(
            new IPricingStrategy[]
            {
                new StandardPricingStrategy(),
                new ExpressPricingStrategy()
            });

        _handler = new CreateShipmentCommandHandler(
            _repository,
            _trackingNumberGenerator,
            pricingService,
            new CreateShipmentCommandValidator());
    }

    private static CreateShipmentCommand CreateValidCommand()
    {
        var sender = new ShipmentContactDto(
            "Jan",
            "Kowalski",
            "123456789",
            new AddressDto("Lubelska", "15", null, "Lublin", "20-001"));

        var recipient = new ShipmentContactDto(
            "Adam",
            "Nowak",
            "987654321",
            new AddressDto("Marszałkowska", "25", "4", "Warszawa", "00-001"));

        return new CreateShipmentCommand(
            sender, recipient, 5m, 30m, 20m, 10m,
            DeliveryType.Standard);
    }

    [Fact]
    public async Task HandleAsync_WithValidCommand_ShouldReturnResult()
    {
        var result = await _handler.HandleAsync(
            CreateValidCommand(), CancellationToken.None);

        Assert.True(result.IsSuccess);

        var value = result.Value;

        Assert.NotEqual(Guid.Empty, value.Id);
        Assert.Equal("DH123456789012", value.TrackingNumber);
        Assert.Equal(20m, value.Price);
        Assert.Equal("PLN", value.Currency);
    }

    [Fact]
    public async Task HandleAsync_WithValidCommand_ShouldPersistShipment()
    {
        var result = await _handler.HandleAsync(
            CreateValidCommand(), CancellationToken.None);

        Assert.True(result.IsSuccess);

        var value = result.Value;

        await _repository.Received(1).AddAsync(
            Arg.Is<Shipment>(shipment =>
                shipment.Id == value.Id &&
                shipment.Status == Status.Created &&
                shipment.Price.Amount == 20m &&
                shipment.TrackingNumber.Value == value.TrackingNumber),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_ShouldMapSenderAndRecipientCorrectly()
    {
        var command = CreateValidCommand();

        var result = await _handler.HandleAsync(
            command, CancellationToken.None);

        Assert.True(result.IsSuccess);

        await _repository.Received(1).AddAsync(
            Arg.Is<Shipment>(shipment =>
                shipment.Sender.FirstName == "Jan" &&
                shipment.Sender.LastName == "Kowalski" &&
                shipment.Sender.PhoneNumber == "123456789" &&
                shipment.Sender.Address.City == "Lublin" &&
                shipment.Sender.Address.ApartmentNumber == null &&
                shipment.Recipient.FirstName == "Adam" &&
                shipment.Recipient.LastName == "Nowak" &&
                shipment.Recipient.PhoneNumber == "987654321" &&
                shipment.Recipient.Address.City == "Warszawa" &&
                shipment.Recipient.Address.ApartmentNumber == "4" &&
                shipment.Weight.Kilograms == 5m &&
                shipment.Dimensions.Length == 30m &&
                shipment.Dimensions.Width == 20m &&
                shipment.Dimensions.Height == 10m),
            Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(DeliveryType.Standard, 20)]
    [InlineData(DeliveryType.Express, 30)]
    public async Task HandleAsync_ShouldCalculateCorrectPrice(
        DeliveryType deliveryType, decimal expectedPrice)
    {
        var command = CreateValidCommand() with
        {
            DeliveryType = deliveryType
        };

        var result = await _handler.HandleAsync(
            command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(expectedPrice, result.Value.Price);
    }

    [Fact]
    public async Task HandleAsync_WithOversizedShipment_ShouldApplySurcharge()
    {
        var command = CreateValidCommand() with
        {
            Length = 80m,
            Width = 70m
        };

        var result = await _handler.HandleAsync(
            command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(30m, result.Value.Price);
    }

    [Fact]
    public async Task HandleAsync_ShouldGenerateTrackingNumberOnce()
    {
        var result = await _handler.HandleAsync(
            CreateValidCommand(), CancellationToken.None);

        Assert.True(result.IsSuccess);

        _trackingNumberGenerator.Received(1).Generate();
    }

    [Fact]
    public async Task HandleAsync_WithInvalidCommand_ShouldReturnValidationFailure()
    {
        var command = CreateValidCommand() with { Weight = 0m };

        var result = await _handler.HandleAsync(
            command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.NotEmpty(result.Errors);

        Assert.All(result.Errors, error =>
            Assert.Equal(ErrorType.Validation, error.Type));

        Assert.Contains(result.Errors, error =>
            error.PropertyName == nameof(CreateShipmentCommand.Weight));
    }

    [Fact]
    public async Task HandleAsync_WithInvalidCommand_ShouldNotPersistShipment()
    {
        var command = CreateValidCommand() with { Weight = 0m };

        var result = await _handler.HandleAsync(
            command, CancellationToken.None);

        Assert.True(result.IsFailure);

        await _repository.DidNotReceive().AddAsync(
            Arg.Any<Shipment>(),
            Arg.Any<CancellationToken>());

        _trackingNumberGenerator.DidNotReceive().Generate();
    }

    [Fact]
    public async Task HandleAsync_ShouldPassCancellationTokenToRepository()
    {
        using var cancellationTokenSource = new CancellationTokenSource();
        var token = cancellationTokenSource.Token;

        var result = await _handler.HandleAsync(
            CreateValidCommand(), token);

        Assert.True(result.IsSuccess);

        await _repository.Received(1).AddAsync(
            Arg.Any<Shipment>(), token);
    }
}