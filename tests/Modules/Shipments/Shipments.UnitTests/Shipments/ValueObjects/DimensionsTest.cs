using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.UnitTests.Shipments.ValueObjects;



public class DimensionsTest
{
    [Theory]
    [InlineData(1, 1, 1)]
    [InlineData(10, 20, 30)]
    [InlineData(120, 1, 50)]
    public void Constructor_WithValidDimensions_ShouldCreateDimensions(
        decimal length, decimal width, decimal height)
    {
        var dimensions = new Dimensions(length, width, height);

        Assert.Equal(length, dimensions.Length);
        Assert.Equal(width, dimensions.Width);
        Assert.Equal(height, dimensions.Height);
    }

    [Theory]
    [InlineData(0, 10, 10)]
    [InlineData(10, 0, 10)]
    [InlineData(10, 10, 0)]
    [InlineData(-1, 10, 10)]
    [InlineData(10, 1000, 10)]
    [InlineData(10, 10, -1)]
    [InlineData(0, 0, 0)]
    [InlineData(-1, -1, 1000)]
    public void Constructor_WithInvalidDimensions_ShouldThrowException(decimal length, decimal width,  decimal height)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Dimensions(length, width, height));
    }
}