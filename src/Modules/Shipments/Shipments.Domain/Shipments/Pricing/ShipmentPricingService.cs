using Shipments.Domain.Shipments.Enums;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.Domain.Shipments.Pricing;

public class ShipmentPricingService(IEnumerable<IPricingStrategy> pricingStrategies)
{
    public Money CalculatePrice(
        DeliveryType deliveryType,
        Weight weight,
        Dimensions dimensions)
    {
        var priceStrategy = pricingStrategies.SingleOrDefault(
            s => s.DeliveryType == deliveryType);
        if (priceStrategy is null)
        {
            throw new InvalidOperationException(
                $"The delivery type {deliveryType} is not supported.");
        }
        
        return priceStrategy.Calculate(weight, dimensions);
        
    }
}