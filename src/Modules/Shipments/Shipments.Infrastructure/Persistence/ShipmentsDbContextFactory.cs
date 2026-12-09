using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Shipments.Infrastructure.Persistence;

public sealed class ShipmentsDbContextFactory
    : IDesignTimeDbContextFactory<ShipmentsDbContext>
{
    public ShipmentsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ShipmentsDbContext>();

        options.UseSqlServer(sql =>
            sql.MigrationsHistoryTable(
                "__EFMigrationsHistory", "shipments"));

        return new ShipmentsDbContext(options.Options);
    }
}