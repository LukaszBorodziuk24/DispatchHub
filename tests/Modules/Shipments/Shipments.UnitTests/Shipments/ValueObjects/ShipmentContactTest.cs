using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.UnitTests.Shipments.ValueObjects;

public class ShipmentContactTests
{
    private static Address CreateAddress()
    {
        return new Address("Lubelska", "15", null, "Chełm", "22-100");
    }

    [Theory]
    [InlineData("Jan", "Kowalski", "123456789")]
    [InlineData("Adam", "Nowak", "987654321")]
    [InlineData("Anna", "Nowak", "012345678")]
    public void Constructor_WithValidContact_ShouldCreateContact(
        string firstName, string lastName, string phoneNumber)
    {
        var address = CreateAddress();

        var contact = new ShipmentContact(
            firstName, lastName, phoneNumber, address);

        Assert.Equal(firstName, contact.FirstName);
        Assert.Equal(lastName, contact.LastName);
        Assert.Equal(phoneNumber, contact.PhoneNumber);
        Assert.Equal(address, contact.Address);
    }

    [Theory]
    [InlineData("12345678")]
    [InlineData("1234567890")]
    [InlineData("12345678A")]
    [InlineData("ABCDEFGHI")]
    [InlineData("123 456 789")]
    [InlineData("123-456-789")]
    [InlineData("+48123456789")]
    [InlineData(" 123456789")]
    [InlineData("123456789 ")]
    [InlineData("12345678９")]
    public void Constructor_WithInvalidPhoneNumber_ShouldThrowException(
        string phoneNumber)
    {
        Assert.Throws<ArgumentException>(() =>
            new ShipmentContact(
                "Jan", "Kowalski", phoneNumber, CreateAddress()));
    }

    [Theory]
    [InlineData("", "Kowalski", "123456789")]
    [InlineData(" ", "Kowalski", "123456789")]
    [InlineData("Jan", "", "123456789")]
    [InlineData("Jan", " ", "123456789")]
    [InlineData("Jan", "Kowalski", "")]
    [InlineData("Jan", "Kowalski", " ")]
    public void Constructor_WithEmptyOrWhiteSpaceFields_ShouldThrowException(
        string firstName, string lastName, string phoneNumber)
    {
        Assert.Throws<ArgumentException>(() =>
            new ShipmentContact(
                firstName, lastName, phoneNumber, CreateAddress()));
    }

    [Theory]
    [InlineData(null, "Kowalski", "123456789")]
    [InlineData("Jan", null, "123456789")]
    [InlineData("Jan", "Kowalski", null)]
    public void Constructor_WithNullRequiredFields_ShouldThrowException(
        string? firstName, string? lastName, string? phoneNumber)
    {
        Assert.Throws<ArgumentNullException>(() =>
            new ShipmentContact(
                firstName!, lastName!, phoneNumber!, CreateAddress()));
    }

    [Fact]
    public void Constructor_WithNullAddress_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new ShipmentContact(
                "Jan", "Kowalski", "123456789", null!));
    }
}