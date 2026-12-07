using Shipments.Domain.Shipments.Enums;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.Domain.Shipments;

public class Shipment
{
    public Guid Id { get; private set; }
    public ShipmentContact Sender { get; private set; }
    public ShipmentContact Recipient { get; private set; }
    public Weight Weight { get; private set; }
    public Dimensions Dimensions { get; private set; }
    public DeliveryType  DeliveryType { get; private set; }
    public Status Status { get; private set; }


    public Shipment(Guid id, ShipmentContact sender, ShipmentContact recipient, Weight weight, Dimensions dimensions,
        DeliveryType deliveryType)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Invalid shipment ID.", nameof(id));
        }
        ArgumentNullException.ThrowIfNull(sender);
        ArgumentNullException.ThrowIfNull(recipient);
        ArgumentNullException.ThrowIfNull(dimensions);
        ArgumentNullException.ThrowIfNull(weight);
        if (!Enum.IsDefined(deliveryType))
        {
            throw new ArgumentException("Invalid delivery type.");
        }
        
        
        Id = id;
        Sender = sender;
        Recipient = recipient;
        Weight = weight;
        Dimensions = dimensions;
        DeliveryType = deliveryType;
        Status = Status.Created;
    }
    
    
    
    
    public void Cancel()
    {
        if (Status != Status.Created)
        {
            throw new InvalidOperationException(
                "Only shipments in Created status can be cancelled.");
        }

        Status = Status.Cancelled;
    }
}