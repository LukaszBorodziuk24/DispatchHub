using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Results;
using Shipments.Application.Shipments.Abstractions;

namespace Shipments.Application.Shipments.Queries.GetShipmentById;

public sealed class GetShipmentByIdQueryHandler(
    IShipmentReadRepository repository) : IRequestHandler<GetShipmentByIdQuery, Result<GetShipmentByIdResult>>
{
    public async Task<Result<GetShipmentByIdResult>> HandleAsync(GetShipmentByIdQuery query, CancellationToken cancellationToken)
    {

        var shipment = await repository.GetByIdAsync(query, cancellationToken);
        if (shipment is null)
            return Result<GetShipmentByIdResult>.Failure(
                new Error(
                    "Shipment.NotFound",
                    "Shipment was not found.",
                    ErrorType.NotFound));
        
        return Result<GetShipmentByIdResult>.Success(shipment);
    }
}