using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shipments.Application.Shipments.Abstractions;
using Shipments.Infrastructure.Persistence;
using Shipments.Infrastructure.Repositories;
using Shipments.Infrastructure.Services;

namespace Shipments.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddShipmentsInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<ShipmentsDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
                sql.MigrationsHistoryTable(
                    "__EFMigrationsHistory", "shipments")));

        services.AddScoped<IShipmentRepository, ShipmentRepository>();
        services.AddScoped<ITrackingNumberGenerator, TrackingNumberGenerator>();
        services.AddScoped<IShipmentReadRepository, ShipmentReadRepository>();

        return services;
    }
    
    public static async Task MigrateShipmentsDatabaseAsync(
        this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ShipmentsDbContext>();

        await context.Database.MigrateAsync();
    }
}