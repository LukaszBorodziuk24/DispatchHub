using Shipments.Application.Shipments.Dtos;

namespace Shipments.Application.Shipments.Queries.GetShipments;

public sealed record GetShipmentsQueryResult(
    IReadOnlyList<ShipmentSummaryDto> Items,
    int TotalCount,
    int PageNumber,
    int PageSize);