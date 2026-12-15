using BuildingBlocks.Application.Messaging;
using Microsoft.AspNetCore.Mvc;
using Shipments.Application.Shipments.Commands.CreateShipment;
using Shipments.Application.Shipments.Queries.GetShipmentById;
using Shipments.Application.Shipments.Queries.GetShipments;
using Shipments.Presentation.Extensions;

namespace Shipments.Presentation.Controllers;

[ApiController]
[Route("shipments")]
public sealed class ShipmentsController(
    IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateShipment(
        [FromBody] CreateShipmentCommand command,
        CancellationToken cancellationToken)
    {
        var result = await mediator.SendAsync(command, cancellationToken);
        if (result.IsFailure)
            return result.ToActionResult();

        return Created($"/shipments/{result.Value.Id}", result.Value);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetShipmentById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetShipmentByIdQuery(id);

        var result = await mediator.SendAsync(query, cancellationToken);
        if (result.IsFailure)
            return result.ToActionResult();

        return Ok(result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetShipments(
        [FromQuery] GetShipmentsQuery query,
        CancellationToken cancellationToken)
    {
        var result = await mediator.SendAsync(query, cancellationToken);
        if (result.IsFailure)
            return result.ToActionResult();

        return Ok(result.Value);
    }
}