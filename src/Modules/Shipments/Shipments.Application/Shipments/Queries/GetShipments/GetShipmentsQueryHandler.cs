using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Results;
using FluentValidation;
using Shipments.Application.Shipments.Abstractions;

namespace Shipments.Application.Shipments.Queries.GetShipments;

public sealed class GetShipmentsQueryHandler(
    IShipmentReadRepository repository) : IRequestHandler<GetShipmentsQuery, Result<GetShipmentsQueryResult>>
{
    public async Task<Result<GetShipmentsQueryResult>> HandleAsync(GetShipmentsQuery query, CancellationToken cancellationToken)
    {
            
        return Result<GetShipmentsQueryResult>.Success(await repository.GetAllAsync(query, cancellationToken));
    }
}