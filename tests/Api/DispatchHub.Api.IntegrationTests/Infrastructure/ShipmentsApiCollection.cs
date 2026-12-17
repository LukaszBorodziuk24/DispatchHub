namespace DispatchHub.Api.IntegrationTests.Infrastructure;

[CollectionDefinition("Shipments API")]
public sealed class ShipmentsApiCollection : ICollectionFixture<SqlServerFixture>;