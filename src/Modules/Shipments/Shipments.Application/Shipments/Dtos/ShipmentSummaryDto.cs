using Shipments.Domain.Shipments.Enums;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.Application.Shipments.Dtos;

public sealed record ShipmentSummaryDto(
    Guid Id,
    string TrackingNumber,
    Status Status,
    DeliveryType DeliveryType,
    decimal Weight,
    decimal Price,
    string Currency);