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
            _repository);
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
}