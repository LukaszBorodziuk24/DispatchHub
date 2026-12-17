using System.Net;
using System.Net.Http.Json;
using DispatchHub.Api.IntegrationTests.Infrastructure;
namespace DispatchHub.Api.IntegrationTests.Shipments;

[Collection("Shipments API")]
public sealed class CreateShipmentTests(SqlServerFixture fixture) : ApiIntegrationTestBase(fixture)
{


    [Fact]
    public async Task CreateShipment_WithValidRequest_Returns201Created()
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

        // Act
        var response = await Client.PostAsJsonAsync("/shipments", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<CreateShipmentResponse>();

        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.False(string.IsNullOrWhiteSpace(result.TrackingNumber));
        Assert.True(result.Price > 0);
        Assert.False(string.IsNullOrWhiteSpace(result.Currency));

        Assert.Equal($"/shipments/{result.Id}", response.Headers.Location?.OriginalString);
    }
    
    [Fact]
    public async Task CreateShipment_WithWeightBelowMinimum_Returns400BadRequest()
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
            weight = 0m,
            length = 30m,
            width = 20m,
            height = 15m,
            deliveryType = 0
        };

        // Act
        var response = await Client.PostAsJsonAsync("/shipments", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateShipment_WithWeightAboveMaximum_Returns400BadRequest()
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
            weight = 31m,
            length = 30m,
            width = 20m,
            height = 15m,
            deliveryType = 0
        };

        // Act
        var response = await Client.PostAsJsonAsync("/shipments", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateShipment_WithInvalidPhoneNumber_Returns400BadRequest()
    {
        // Arrange
        var request = new
        {
            sender = new
            {
                firstName = "John",
                lastName = "Smith",
                phoneNumber = "12345",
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

        // Act
        var response = await Client.PostAsJsonAsync("/shipments", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateShipment_WithInvalidPostalCode_Returns400BadRequest()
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
                    postalCode = "12345"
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

        // Act
        var response = await Client.PostAsJsonAsync("/shipments", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateShipment_WithInvalidDeliveryType_Returns400BadRequest()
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
            deliveryType = 99
        };

        // Act
        var response = await Client.PostAsJsonAsync("/shipments", request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    

    private sealed record CreateShipmentResponse(
        Guid Id,
        string TrackingNumber,
        decimal Price,
        string Currency);
}