namespace Shipments.Domain.Shipments.ValueObjects;

public sealed record Money
{
    public decimal Amount { get; }
    public string Currency => "PLN";

    public Money(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount), "Amount cannot be negative.");
        }

        Amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
    }
}