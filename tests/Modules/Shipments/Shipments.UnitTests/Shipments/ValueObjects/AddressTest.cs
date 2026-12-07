using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.UnitTests.Shipments.ValueObjects;

public class AddressTests
{
    [Theory]
    [InlineData("Lubelska", "15", "9", "Chełm", "22-100")]
    [InlineData("Warszawska", "12A", null, "Lublin", "20-001")]
    [InlineData("Marszałkowska", "20", "5A", "Warszawa", "00-001")]
    public void Constructor_WithValidAddress_ShouldCreateAddress(
        string street, string buildingNumber, string? apartmentNumber,
        string city, string postalCode)
    {
        var address = new Address(
            street, buildingNumber, apartmentNumber, city, postalCode);

        Assert.Equal(street, address.Street);
        Assert.Equal(buildingNumber, address.BuildingNumber);
        Assert.Equal(apartmentNumber, address.ApartmentNumber);
        Assert.Equal(city, address.City);
        Assert.Equal(postalCode, address.PostalCode);
    }

    [Theory]
    [InlineData("22100")]
    [InlineData("2-100")]
    [InlineData("222-100")]
    [InlineData("22-10")]
    [InlineData("22-1000")]
    [InlineData("AB-123")]
    [InlineData("22-ABC")]
    [InlineData("22 100")]
    [InlineData(" 22-100")]
    [InlineData("22-100 ")]
    [InlineData("22-100\n")]
    public void Constructor_WithInvalidPostalCode_ShouldThrowException(
        string postalCode)
    {
        Assert.Throws<ArgumentException>(() =>
            new Address("Lubelska", "15", null, "Chełm", postalCode));
    }

    [Theory]
    [InlineData("", "15", "Chełm", "22-100")]
    [InlineData(" ", "15", "Chełm", "22-100")]
    [InlineData("Lubelska", "", "Chełm", "22-100")]
    [InlineData("Lubelska", " ", "Chełm", "22-100")]
    [InlineData("Lubelska", "15", "", "22-100")]
    [InlineData("Lubelska", "15", " ", "22-100")]
    [InlineData("Lubelska", "15", "Chełm", "")]
    [InlineData("Lubelska", "15", "Chełm", " ")]
    public void Constructor_WithEmptyOrWhiteSpaceFields_ShouldThrowException(
        string street, string buildingNumber, string city, string postalCode)
    {
        Assert.Throws<ArgumentException>(() =>
            new Address(street, buildingNumber, null, city, postalCode));
    }

    [Theory]
    [InlineData(null, "15", "Chełm", "22-100")]
    [InlineData("Lubelska", null, "Chełm", "22-100")]
    [InlineData("Lubelska", "15", null, "22-100")]
    [InlineData("Lubelska", "15", "Chełm", null)]
    public void Constructor_WithNullRequiredFields_ShouldThrowException(
        string? street, string? buildingNumber, string? city, string? postalCode)
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Address(street!, buildingNumber!, null, city!, postalCode!));
    }
}