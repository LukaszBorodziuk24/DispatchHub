using Shipments.Domain.Shipments.Enums;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.Domain.Shipments.Pricing;

public class ExpressPricingStrategy : BasePricingStrategy
{
    public override DeliveryType DeliveryType => DeliveryType.Express;
    protected override decimal BasePrice => 20m;
}