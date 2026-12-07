namespace Shipments.Domain.Shipments.ValueObjects;

public sealed record Dimensions
{
    private const decimal MinValue = 1;
    private const decimal MaxValue = 120;
    public decimal Length { get;}
    public decimal Width { get;}
    public decimal Height { get; }

    public Dimensions(decimal length, decimal width, decimal height)
    {
        
        ValidateDimension(length, nameof(length));
        ValidateDimension(width, nameof(width));
        ValidateDimension(height, nameof(height));
        
        Length = length;
        Width = width;
        Height = height;
    }
    
    
    private static void ValidateDimension(decimal value, string paramName)
    {
        if (value is < MinValue or > MaxValue)
            throw new ArgumentOutOfRangeException(
                paramName,
                value,
                $"Dimension must be between {MinValue} and {MaxValue} cm.");
    }
}