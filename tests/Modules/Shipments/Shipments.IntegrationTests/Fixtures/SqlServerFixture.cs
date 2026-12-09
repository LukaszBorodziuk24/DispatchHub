using Microsoft.EntityFrameworkCore;
using Shipments.Infrastructure.Persistence;
using Testcontainers.MsSql;

namespace Shipments.IntegrationTests.Fixtures;

public sealed class SqlServerFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _container =
        new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
            .WithPassword("DispatchHub_Test123!")
            .Build();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        await using var context = CreateDbContext();

        await context.Database.MigrateAsync();
    }

    public ShipmentsDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ShipmentsDbContext>()
            .UseSqlServer(
                _container.GetConnectionString(),
                sql => sql.MigrationsHistoryTable(
                    "__EFMigrationsHistory", "shipments"))
            .Options;

        return new ShipmentsDbContext(options);
    }

    public async Task DisposeAsync()
    {
        await _container.DisposeAsync();
    }
}