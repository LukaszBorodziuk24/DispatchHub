using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.UnitTests.Shipments.ValueObjects;

public class TrackingNumberTests
{
    [Theory]
    [InlineData("DH123456789012")]
    [InlineData("DH000000000000")]
    [InlineData("DH999999999999")]
    public void Constructor_WithValidValue_ShouldCreateTrackingNumber(
        string value)
    {
        var trackingNumber = new TrackingNumber(value);

        Assert.Equal(value, trackingNumber.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("DH12345678901")]
    [InlineData("DH1234567890123")]
    [InlineData("AB123456789012")]
    [InlineData("dh123456789012")]
    [InlineData("123456789012")]
    [InlineData("DH123456789ABC")]
    [InlineData("DH12345678901 ")]
    [InlineData(" DH123456789012")]
    [InlineData("DH123456789012 ")]
    [InlineData("DH123456789012\n")]
    [InlineData("DH１２３４５６７８９０１２")]
    public void Constructor_WithInvalidValue_ShouldThrowException(
        string value)
    {
        Assert.Throws<ArgumentException>(() =>
            new TrackingNumber(value));
    }

    [Fact]
    public void Constructor_WithNullValue_ShouldThrowException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new TrackingNumber(null!));
    }

    [Fact]
    public void Equals_WithSameValue_ShouldReturnTrue()
    {
        var first = new TrackingNumber("DH123456789012");
        var second = new TrackingNumber("DH123456789012");

        Assert.Equal(first, second);
    }

    [Fact]
    public void Equals_WithDifferentValues_ShouldReturnFalse()
    {
        var first = new TrackingNumber("DH123456789012");
        var second = new TrackingNumber("DH987654321098");

        Assert.NotEqual(first, second);
    }
}