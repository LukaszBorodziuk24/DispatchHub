using FluentValidation;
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

        Assert.Same(expected, result);
    }

    [Fact]
    public async Task HandleAsync_WithInvalidQuery_ShouldThrowValidationException()
    {
        var query = new GetShipmentsQuery(PageSize: 101);

        await Assert.ThrowsAsync<ValidationException>(() =>
            _handler.HandleAsync(query, CancellationToken.None));

        await _repository.DidNotReceive()
            .GetAllAsync(
                Arg.Any<GetShipmentsQuery>(),
                Arg.Any<CancellationToken>());
    }
}