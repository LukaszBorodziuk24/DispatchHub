using Shipments.Domain.Shipments.Enums;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.Domain.Shipments.Pricing;

public class StandardPricingStrategy : BasePricingStrategy
{
    public override DeliveryType DeliveryType => DeliveryType.Standard;
    protected override decimal BasePrice => 10m;
}