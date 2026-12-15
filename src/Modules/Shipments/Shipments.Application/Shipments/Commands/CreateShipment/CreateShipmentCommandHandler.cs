using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Results;
using FluentValidation;
using Shipments.Application.Shipments.Abstractions;
using Shipments.Application.Shipments.Extensions;
using Shipments.Application.Shipments.Mappings;
using Shipments.Domain.Shipments;
using Shipments.Domain.Shipments.Pricing;
using Shipments.Domain.Shipments.ValueObjects;

namespace Shipments.Application.Shipments.Commands.CreateShipment;

public sealed class CreateShipmentCommandHandler(
    IShipmentRepository repository,
    ITrackingNumberGenerator trackingNumberGenerator,
    ShipmentPricingService pricingService,
    IValidator<CreateShipmentCommand> validator
    ) : IRequestHandler<CreateShipmentCommand, Result<CreateShipmentResult>>
{
    public async Task<Result<CreateShipmentResult>> HandleAsync(
        CreateShipmentCommand command,
        CancellationToken cancellationToken)
    {
        
        var validation = await validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
            return Result<CreateShipmentResult>.Failure(validation.ToErrors());
        
        var shipmentId = Guid.NewGuid();
        var weight = new Weight(command.Weight);
        var dimensions = new Dimensions(command.Length, command.Width, command.Height);
        var sender = ShipmentContactMapper.Map(command.Sender);
        var recipient = ShipmentContactMapper.Map(command.Recipient);
        var deliveryType = command.DeliveryType;
        var trackingNumber = trackingNumberGenerator.Generate();
        var price = pricingService.CalculatePrice(deliveryType, weight, dimensions);
        
        var shipment = new Shipment(shipmentId, sender, recipient, 
            weight, dimensions, deliveryType, trackingNumber, price);

        await repository.AddAsync(shipment, cancellationToken);
        
        var shipmentResult =  new CreateShipmentResult(
            shipment.Id,
            shipment.TrackingNumber.Value,
            shipment.Price.Amount,
            shipment.Price.Currency);
        
        return Result<CreateShipmentResult>.Success(shipmentResult);


    }
}