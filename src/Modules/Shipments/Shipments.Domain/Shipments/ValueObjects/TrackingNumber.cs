using System.Text.RegularExpressions;

namespace Shipments.Domain.Shipments.ValueObjects;

public sealed record TrackingNumber
{
    private const string Pattern = @"\ADH[0-9]{12}\z";

    public string Value { get; }

    public TrackingNumber(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        if (!Regex.IsMatch(value, Pattern))
        {
            throw new ArgumentException(
                "Tracking number must consist of the DH prefix followed by 12 digits.",
                nameof(value));
        }

        Value = value;
    }
}