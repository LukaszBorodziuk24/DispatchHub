namespace Shipments.Domain.Shipments.ValueObjects;

public enum Status
{
    Created,
    Assigned,
    PickedUp,
    OutForDelivery,
    Delivered,
    DeliveryFailed,
    ReturnRequired,
    Cancelled
}