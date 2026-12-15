using BuildingBlocks.Application.Results;
using NSubstitute;
using Shipments.Application.Shipments.Abstractions;
using Shipments.Application.Shipments.Dtos;
using Shipments.Application.Shipments.Queries.GetShipments;

namespace Shipments.UnitTests.Shipments.Queries.GetShipments;

public sealed class GetShipmentsQueryHandlerTests
{
    private readonly IShipmentReadRepository _repository;
    private readonly GetShipmentsQueryHandler _handler;

    public GetShipmentsQueryHandlerTests()
    {
        _repository = Substitute.For<IShipmentReadRepository>();

        _handler = new GetShipmentsQueryHandler(
            _repository,
            new GetShipmentsQueryValidator());
    }

    [Fact]
    public async Task HandleAsync_WithValidQuery_ShouldCallRepository()
    {
        var query = new GetShipmentsQuery();

        var expected = new GetShipmentsQueryResult(
            Array.Empty<ShipmentSummaryDto>(),
            0,
            query.PageNumber,
            query.PageSize);

        _repository.GetAllAsync(query, CancellationToken.None)
            .Returns(expected);

        await _handler.HandleAsync(query, CancellationToken.None);

        await _repository.Received(1)
            .GetAllAsync(query, CancellationToken.None);
    }

    [Fact]
    public async Task HandleAsync_ShouldReturnRepositoryResult()
    {
        var query = new GetShipmentsQuery();

        var expected = new GetShipmentsQueryResult(
            Array.Empty<ShipmentSummaryDto>(),
            0,
            query.PageNumber,
            query.PageSize);

        _repository.GetAllAsync(query, CancellationToken.None)
            .Returns(expected);

        var result = await _handler.HandleAsync(
            query, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Errors);
        Assert.Same(expected, result.Value);
    }

    [Fact]
    public async Task HandleAsync_WithInvalidQuery_ShouldReturnValidationFailure()
    {
        var query = new GetShipmentsQuery(PageSize: 101);

        var result = await _handler.HandleAsync(
            query, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.NotEmpty(result.Errors);

        Assert.All(result.Errors, error =>
            Assert.Equal(ErrorType.Validation, error.Type));

        Assert.Contains(result.Errors, error =>
            error.PropertyName == nameof(GetShipmentsQuery.PageSize));

        await _repository.DidNotReceive()
            .GetAllAsync(
                Arg.Any<GetShipmentsQuery>(),
                Arg.Any<CancellationToken>());
    }
}