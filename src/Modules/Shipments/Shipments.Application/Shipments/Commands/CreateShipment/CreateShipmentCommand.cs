using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Results;
using Shipments.Application.Shipments.Dtos;
using Shipments.Domain.Shipments.Enums;

namespace Shipments.Application.Shipments.Commands.CreateShipment;

public sealed record CreateShipmentCommand(
    ShipmentContactDto Sender,
    ShipmentContactDto Recipient,
    decimal Weight,
    decimal Length,
    decimal Width,
    decimal Height,
    DeliveryType DeliveryType) : IRequest<Result<CreateShipmentResult>>;