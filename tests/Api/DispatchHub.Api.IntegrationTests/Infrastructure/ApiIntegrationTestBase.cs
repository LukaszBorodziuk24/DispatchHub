using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shipments.Infrastructure.Persistence;

namespace DispatchHub.Api.IntegrationTests.Infrastructure;

public abstract class ApiIntegrationTestBase : IAsyncLifetime, IDisposable
{
    protected readonly CustomWebApplicationFactory Factory;
    protected readonly HttpClient Client;

    protected ApiIntegrationTestBase(SqlServerFixture fixture)
    {
        Factory = new CustomWebApplicationFactory(fixture);
        Client = Factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        await using var scope = Factory.Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ShipmentsDbContext>();

        await dbContext.Shipments.ExecuteDeleteAsync();
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        Client.Dispose();
        Factory.Dispose();
        GC.SuppressFinalize(this);
    }
}