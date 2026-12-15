using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Results;

namespace Shipments.Application.Shipments.Queries.GetShipmentById;

public sealed record GetShipmentByIdQuery(Guid Id) : IRequest<Result<GetShipmentByIdResult>>;
