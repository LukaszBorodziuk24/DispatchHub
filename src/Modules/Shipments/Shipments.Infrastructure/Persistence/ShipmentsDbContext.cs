using Microsoft.EntityFrameworkCore;
using Shipments.Domain.Shipments;

namespace Shipments.Infrastructure.Persistence;

public sealed class ShipmentsDbContext(
    DbContextOptions<ShipmentsDbContext> options)
    : DbContext(options)
{
    public DbSet<Shipment> Shipments => Set<Shipment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("shipments");
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ShipmentsDbContext).Assembly);
    }
}