using FluentValidation;
using Shipments.Application.Shipments.Abstractions;

namespace Shipments.Application.Shipments.Queries.GetShipmentById;

public sealed class GetShipmentByIdQueryHandler(
    IShipmentReadRepository repository, 
    IValidator<GetShipmentByIdQuery> validator)
{
    public async Task<GetShipmentByIdResult?> HandleAsync(GetShipmentByIdQuery query, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(query,cancellationToken);
        return await repository.GetByIdAsync(query, cancellationToken);
    }
}