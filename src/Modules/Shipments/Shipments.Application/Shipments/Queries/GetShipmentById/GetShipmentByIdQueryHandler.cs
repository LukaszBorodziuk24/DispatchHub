using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Results;
using FluentValidation;
using Shipments.Application.Shipments.Abstractions;
using Shipments.Application.Shipments.Extensions;

namespace Shipments.Application.Shipments.Queries.GetShipmentById;

public sealed class GetShipmentByIdQueryHandler(
    IShipmentReadRepository repository, 
    IValidator<GetShipmentByIdQuery> validator) : IRequestHandler<GetShipmentByIdQuery, Result<GetShipmentByIdResult>>
{
    public async Task<Result<GetShipmentByIdResult>> HandleAsync(GetShipmentByIdQuery query, CancellationToken cancellationToken)
    {
        var validation =  await validator.ValidateAsync(query,cancellationToken);
        if (!validation.IsValid)
            return Result<GetShipmentByIdResult>.Failure(validation.ToErrors());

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