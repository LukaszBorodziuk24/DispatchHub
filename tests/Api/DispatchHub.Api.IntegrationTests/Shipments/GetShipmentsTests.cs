using System.Net;
using System.Net.Http.Json;
using DispatchHub.Api.IntegrationTests.Infrastructure;
namespace DispatchHub.Api.IntegrationTests.Shipments;

[Collection("Shipments API")]
public sealed class GetShipmentsTests(SqlServerFixture fixture) : ApiIntegrationTestBase(fixture)
{
   [Fact]
    public async Task GetShipments_WithValidRequest_Returns200Ok()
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
        var response = await Client.GetAsync("/shipments?pageNumber=1&pageSize=10");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<GetShipmentsResponse>();

        Assert.NotNull(result);
        Assert.Contains(result.Items, shipment => shipment.Id == createdShipment.Id);
        Assert.True(result.TotalCount >= 1);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(10, result.PageSize);
    }

    [Fact]
    public async Task GetShipments_WithPageSizeAboveMaximum_Returns400BadRequest()
    {
        // Arrange

        // Act
        var response = await Client.GetAsync("/shipments?pageSize=101");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetShipments_WithInvalidPageNumber_Returns400BadRequest()
    {
        // Arrange

        // Act
        var response = await Client.GetAsync("/shipments?pageNumber=0");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetShipments_WithInvalidTrackingNumber_Returns400BadRequest()
    {
        // Arrange
        const string trackingNumber = "INVALID";

        // Act
        var response = await Client.GetAsync(
            $"/shipments?trackingNumber={trackingNumber}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetShipments_WithInvalidStatus_Returns400BadRequest()
    {
        // Arrange

        // Act
        var response = await Client.GetAsync("/shipments?status=999");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    
    [Fact]
    public async Task GetShipments_WithNoShipments_ReturnsEmptyList()
    {
        // Arrange
        var response = await Client.GetAsync("/shipments?pageNumber=1&pageSize=10");
    
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        // Act
        var result = await response.Content.ReadFromJsonAsync<GetShipmentsResponse>();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(10, result.PageSize);
    }


    private sealed record CreateShipmentResponse(
        Guid Id,
        string TrackingNumber,
        decimal Price,
        string Currency);

    private sealed record GetShipmentsResponse(
        IReadOnlyList<ShipmentSummaryResponse> Items,
        int TotalCount,
        int PageNumber,
        int PageSize);

    private sealed record ShipmentSummaryResponse(
        Guid Id,
        string TrackingNumber,
        int Status,
        int DeliveryType,
        decimal Weight,
        decimal Price,
        string Currency);
}
