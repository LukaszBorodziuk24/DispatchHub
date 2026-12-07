using Shipments.Domain.Shipments.Enums;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.Domain.Shipments.Pricing;

public interface IPricingStrategy
{
    DeliveryType DeliveryType { get; }
    Money Calculate(Weight weight, Dimensions dimensions);
}