using BuildingBlocks.Application.Messaging;
using FluentValidation;
using Shipments.Application.Shipments.Abstractions;

namespace Shipments.Application.Shipments.Queries.GetShipments;

public sealed class GetShipmentsQueryHandler(
    IShipmentReadRepository repository,
    IValidator<GetShipmentsQuery> validator) : IRequestHandler<GetShipmentsQuery, GetShipmentsQueryResult>
{
    public async Task<GetShipmentsQueryResult> HandleAsync(GetShipmentsQuery query, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(query,cancellationToken);
        return await repository.GetAllAsync(query, cancellationToken);
    }
}