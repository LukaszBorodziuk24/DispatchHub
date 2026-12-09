namespace Shipments.Application.Shipments.Commands.CreateShipment;

public sealed record CreateShipmentResult(
    Guid Id,
    string TrackingNumber,
    decimal Price,
    string Currency);