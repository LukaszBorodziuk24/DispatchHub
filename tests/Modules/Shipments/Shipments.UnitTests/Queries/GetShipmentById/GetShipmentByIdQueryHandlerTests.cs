using BuildingBlocks.Application.Results;
using NSubstitute;
using Shipments.Application.Shipments.Abstractions;
using Shipments.Application.Shipments.Dtos;
using Shipments.Application.Shipments.Queries.GetShipmentById;
using Shipments.Domain.Shipments.Enums;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.UnitTests.Shipments.Queries.GetShipmentById;

public sealed class GetShipmentByIdQueryHandlerTests
{
    private readonly IShipmentReadRepository _repository;
    private readonly GetShipmentByIdQueryHandler _handler;

    public GetShipmentByIdQueryHandlerTests()
    {
        _repository = Substitute.For<IShipmentReadRepository>();

        _handler = new GetShipmentByIdQueryHandler(
            _repository,
            new GetShipmentByIdQueryValidator());
    }

    [Fact]
    public async Task HandleAsync_WithValidQuery_ShouldCallRepository()
    {
        var query = new GetShipmentByIdQuery(Guid.NewGuid());

        await _handler.HandleAsync(query, CancellationToken.None);

        await _repository.Received(1)
            .GetByIdAsync(query, CancellationToken.None);
    }

    [Fact]
    public async Task HandleAsync_WhenShipmentDoesNotExist_ShouldReturnNotFoundFailure()
    {
        var query = new GetShipmentByIdQuery(Guid.NewGuid());

        _repository.GetByIdAsync(query, CancellationToken.None)
            .Returns((GetShipmentByIdResult?)null);

        var result = await _handler.HandleAsync(
            query, CancellationToken.None);

        Assert.True(result.IsFailure);

        var error = Assert.Single(result.Errors);

        Assert.Equal(ErrorType.NotFound, error.Type);
        Assert.Equal("Shipment.NotFound", error.Code);
        Assert.Equal("Shipment was not found.", error.Message);
    }

    [Fact]
    public async Task HandleAsync_WithInvalidQuery_ShouldReturnValidationFailure()
    {
        var query = new GetShipmentByIdQuery(Guid.Empty);

        var result = await _handler.HandleAsync(
            query, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.NotEmpty(result.Errors);

        Assert.All(result.Errors, error =>
            Assert.Equal(ErrorType.Validation, error.Type));

        Assert.Contains(result.Errors, error =>
            error.PropertyName == nameof(GetShipmentByIdQuery.Id));

        await _repository.DidNotReceive()
            .GetByIdAsync(
                Arg.Any<GetShipmentByIdQuery>(),
                Arg.Any<CancellationToken>());
    }
    
    [Fact]
    public async Task HandleAsync_WhenShipmentExists_ShouldReturnSuccess()
    {
        var query = new GetShipmentByIdQuery(Guid.NewGuid());

        var contact = new ShipmentContactDto(
            "Jan",
            "Kowalski",
            "123456789",
            new AddressDto("Lubelska", "15", null, "Lublin", "20-001"));

        var shipment = new GetShipmentByIdResult(
            query.Id,
            contact,
            contact,
            5m,
            30m,
            20m,
            10m,
            DeliveryType.Standard,
            Status.Created,
            "DH123456789012",
            20m,
            "PLN");

        _repository.GetByIdAsync(query, CancellationToken.None)
            .Returns(shipment);

        var result = await _handler.HandleAsync(
            query, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Errors);
        Assert.Same(shipment, result.Value);
    }
}