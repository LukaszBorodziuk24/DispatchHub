using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.Domain.Shipments.Pricing;

public class ShipmentPricingService(IEnumerable<IPricingStrategy> pricingStrategies)
{
    public Money CalculatePrice(Shipment shipment)
    {
        var priceStrategy = pricingStrategies.SingleOrDefault(
            s => s.DeliveryType == shipment.DeliveryType);
        if (priceStrategy is null)
        {
            throw new InvalidOperationException(
                $"The delivery type {shipment.DeliveryType} is not supported.");
        }
        
        return priceStrategy.Calculate(shipment.Weight, shipment.Dimensions);
        
    }
}