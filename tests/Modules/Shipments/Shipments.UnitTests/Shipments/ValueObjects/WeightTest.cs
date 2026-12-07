using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.UnitTests.Shipments.ValueObjects;

public class WeightTest
{
    [Theory]
    [InlineData(0.1)]
    [InlineData(15)]
    [InlineData(30)]
    public void Constructor_WithValidWeight_ShouldCreateWeight(
        decimal kilograms)
    {
        var weight = new Weight(kilograms);

        Assert.Equal(kilograms, weight.Kilograms);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(0.09)]
    [InlineData(30.01)]
    [InlineData(31)]
    public void Constructor_WithInvalidWeight_ShouldThrowException(
        decimal kilograms)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Weight(kilograms));
    }
}