using Shipments.Application.Shipments.Abstractions;
using Shipments.Domain.Shipments;
using Shipments.Infrastructure.Persistence;

namespace Shipments.Infrastructure.Repositories;

public class ShipmentRepository(ShipmentsDbContext context) : IShipmentRepository
{
    public async Task AddAsync(Shipment shipment, CancellationToken cancellationToken)
    {
        context.Shipments.Add(shipment);
        await context.SaveChangesAsync(cancellationToken);
    }
}