using BuildingBlocks.Application.Messaging;
using FluentValidation;
using Shipments.Application.Shipments.Abstractions;

namespace Shipments.Application.Shipments.Queries.GetShipmentById;

public sealed class GetShipmentByIdQueryHandler(
    IShipmentReadRepository repository, 
    IValidator<GetShipmentByIdQuery> validator) : IRequestHandler<GetShipmentByIdQuery, GetShipmentByIdResult?>
{
    public async Task<GetShipmentByIdResult?> HandleAsync(GetShipmentByIdQuery query, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(query,cancellationToken);
        return await repository.GetByIdAsync(query, cancellationToken);
    }
}