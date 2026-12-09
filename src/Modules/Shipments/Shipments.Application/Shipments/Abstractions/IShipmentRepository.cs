using Shipments.Domain.Shipments;

namespace Shipments.Application.Shipments.Abstractions;

public interface IShipmentRepository
{
    Task AddAsync(Shipment shipment, CancellationToken cancellationToken);
}