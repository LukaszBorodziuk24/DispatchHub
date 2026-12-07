using Shipments.Domain.Shipments.Enums;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.Domain.Shipments.Pricing;

public abstract class BasePricingStrategy : IPricingStrategy
{
    protected abstract decimal BasePrice { get; }
    private const decimal PricePerKilogram = 2m;
    private const decimal OversizedDimensionThreshold = 60;
    private const decimal OversizedDimensionSurcharge = 10;
    public abstract DeliveryType DeliveryType { get; }

    public Money Calculate(Weight weight, Dimensions dimensions)
    {
        decimal extraFee = 0;
        if (dimensions.Height > OversizedDimensionThreshold || dimensions.Width > OversizedDimensionThreshold || dimensions.Length > OversizedDimensionThreshold)
            extraFee = OversizedDimensionSurcharge;
        var price = BasePrice +  weight.Kilograms * PricePerKilogram + extraFee;
        return new Money(price);
        
    }
}