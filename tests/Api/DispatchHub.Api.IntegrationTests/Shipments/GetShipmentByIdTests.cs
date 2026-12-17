using System.Net;
using System.Net.Http.Json;
using DispatchHub.Api.IntegrationTests.Infrastructure;
namespace DispatchHub.Api.IntegrationTests.Shipments;

[Collection("Shipments API")]
public sealed class GetShipmentByIdTests(SqlServerFixture fixture) : ApiIntegrationTestBase(fixture)
{
    [Fact]
    public async Task GetShipmentById_WithExistingId_Returns200Ok()
    {
        // Arrange
        var request = new
        {
            sender = new
            {
                firstName = "John",
                lastName = "Smith",
                phoneNumber = "123456789",
                address = new
                {
                    street = "Main Street",
                    buildingNumber = "12",
                    apartmentNumber = (string?)null,
                    city = "Warsaw",
                    postalCode = "00-001"
                }
            },
            recipient = new
            {
                firstName = "Jane",
                lastName = "Doe",
                phoneNumber = "987654321",
                address = new
                {
                    street = "Second Street",
                    buildingNumber = "5",
                    apartmentNumber = "2",
                    city = "Krakow",
                    postalCode = "30-001"
                }
            },
            weight = 5.5m,
            length = 30m,
            width = 20m,
            height = 15m,
            deliveryType = 0
        };

        var createResponse = await Client.PostAsJsonAsync("/shipments", request);
        var createdShipment = await createResponse.Content
            .ReadFromJsonAsync<CreateShipmentResponse>();

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.NotNull(createdShipment);

        // Act
        var response = await Client.GetAsync($"/shipments/{createdShipment.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<GetShipmentByIdResponse>();

        Assert.NotNull(result);
        Assert.Equal(createdShipment.Id, result.Id);
        Assert.Equal(createdShipment.TrackingNumber, result.TrackingNumber);
    }

    [Fact]
    public async Task GetShipmentById_WithNonExistingId_Returns404NotFound()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/shipments/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetShipmentById_WithEmptyId_Returns400BadRequest()
    {
        // Arrange
        var id = Guid.Empty;

        // Act
        var response = await Client.GetAsync($"/shipments/{id}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    

    private sealed record CreateShipmentResponse(
        Guid Id,
        string TrackingNumber,
        decimal Price,
        string Currency);

    private sealed record GetShipmentByIdResponse(
        Guid Id,
        string TrackingNumber);
}