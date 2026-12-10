using Shipments.Application.Shipments.Dtos;
using Shipments.Domain.Shipments.Enums;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.Application.Shipments.Queries.GetShipmentById;

public sealed record GetShipmentByIdResult(
    Guid Id,
    ShipmentContactDto Sender,
    ShipmentContactDto Recipient,
    decimal Weight,
    decimal Length,
    decimal Width,
    decimal Height,
    DeliveryType DeliveryType,
    Status Status,
    string TrackingNumber,
    decimal Price,
    string Currency);