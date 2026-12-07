namespace Shipments.Domain.Shipments.ValueObjects;

public sealed record class Weight
{
    private const decimal MinimumWeight = 0.1m;
    private const decimal MaximumWeight = 30m;
    
    public decimal Kilograms { get;}
    
    public Weight(decimal kilograms)
    {
        ValidateWeight(kilograms, nameof(kilograms));

        Kilograms = kilograms;
    }

    private static void ValidateWeight(decimal weight, string paramName)
    {
        if (weight is < MinimumWeight or > MaximumWeight)
            throw new ArgumentOutOfRangeException(
                paramName,
                weight,
                $"{paramName} must be between {MinimumWeight} and {MaximumWeight} kg.");
    }
}