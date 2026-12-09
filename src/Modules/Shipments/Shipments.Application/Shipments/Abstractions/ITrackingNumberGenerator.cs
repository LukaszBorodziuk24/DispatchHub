using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.Application.Shipments.Abstractions;

public interface ITrackingNumberGenerator
{
    TrackingNumber Generate();
}