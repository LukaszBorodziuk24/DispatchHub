using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Results;
using Shipments.Domain.Shipments.Enums;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.Application.Shipments.Queries.GetShipments;

public sealed record GetShipmentsQuery(
    Status? Status = null,
    DeliveryType? DeliveryType = null,
    string? TrackingNumber = null,
    ShipmentSortBy SortBy = ShipmentSortBy.Id,
    SortDirection SortDirection = SortDirection.Ascending,
    int PageNumber = 1,
    int PageSize = 20): IRequest<Result<GetShipmentsQueryResult>>;