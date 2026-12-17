using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shipments.Infrastructure.Persistence;

namespace DispatchHub.Api.IntegrationTests.Infrastructure;

public sealed class CustomWebApplicationFactory(
    SqlServerFixture sqlServerFixture)
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting(
            "ConnectionStrings:DefaultConnection",
            sqlServerFixture.ConnectionString);
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<ShipmentsDbContext>>();
            services.RemoveAll<ShipmentsDbContext>();

            services.AddDbContext<ShipmentsDbContext>(options =>
                options.UseSqlServer(
                    sqlServerFixture.ConnectionString,
                    sql => sql.MigrationsHistoryTable(
                        "__EFMigrationsHistory",
                        "shipments")));
        });
    }
}