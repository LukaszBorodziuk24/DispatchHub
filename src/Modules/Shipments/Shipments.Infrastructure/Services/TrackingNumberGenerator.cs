using Shipments.Application.Shipments.Abstractions;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.Infrastructure.Services;

public class TrackingNumberGenerator : ITrackingNumberGenerator
{
    public TrackingNumber Generate()
    {
        var number = Random.Shared.NextInt64(0, 1_000_000_000_000);

        return new TrackingNumber($"DH{number:D12}");
    }
}