using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Results;
using FluentValidation;
using Shipments.Application.Shipments.Abstractions;
using Shipments.Application.Shipments.Extensions;

namespace Shipments.Application.Shipments.Queries.GetShipments;

public sealed class GetShipmentsQueryHandler(
    IShipmentReadRepository repository,
    IValidator<GetShipmentsQuery> validator) : IRequestHandler<GetShipmentsQuery, Result<GetShipmentsQueryResult>>
{
    public async Task<Result<GetShipmentsQueryResult>> HandleAsync(GetShipmentsQuery query, CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(query,cancellationToken);
        if (!validation.IsValid)
            return Result<GetShipmentsQueryResult>.Failure(validation.ToErrors());
            
        return Result<GetShipmentsQueryResult>.Success(await repository.GetAllAsync(query, cancellationToken));
    }
}