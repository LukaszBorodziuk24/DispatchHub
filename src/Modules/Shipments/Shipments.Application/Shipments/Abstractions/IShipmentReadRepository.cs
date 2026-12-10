using Shipments.Application.Shipments.Queries.GetShipmentById;
using Shipments.Application.Shipments.Queries.GetShipments;

namespace Shipments.Application.Shipments.Abstractions;

public interface IShipmentReadRepository
{
    Task<GetShipmentByIdResult?> GetByIdAsync(GetShipmentByIdQuery query, CancellationToken cancellationToken);
    Task<GetShipmentsQueryResult> GetAllAsync(GetShipmentsQuery query, CancellationToken cancellationToken);
}