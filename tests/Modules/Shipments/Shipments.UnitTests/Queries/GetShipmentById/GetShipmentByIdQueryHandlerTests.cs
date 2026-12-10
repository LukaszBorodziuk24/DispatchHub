using FluentValidation;
using NSubstitute;
using Shipments.Application.Shipments.Abstractions;
using Shipments.Application.Shipments.Queries.GetShipmentById;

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
    public async Task HandleAsync_WhenShipmentDoesNotExist_ShouldReturnNull()
    {
        var query = new GetShipmentByIdQuery(Guid.NewGuid());

        _repository.GetByIdAsync(query, CancellationToken.None)
            .Returns((GetShipmentByIdResult?)null);

        var result = await _handler.HandleAsync(
            query, CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task HandleAsync_WithInvalidQuery_ShouldThrowValidationException()
    {
        var query = new GetShipmentByIdQuery(Guid.Empty);

        await Assert.ThrowsAsync<ValidationException>(() =>
            _handler.HandleAsync(query, CancellationToken.None));

        await _repository.DidNotReceive()
            .GetByIdAsync(
                Arg.Any<GetShipmentByIdQuery>(),
                Arg.Any<CancellationToken>());
    }
}