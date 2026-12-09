using Microsoft.AspNetCore.Mvc;
using Shipments.Application.Shipments.Commands.CreateShipment;

namespace Shipments.Presentation.Controllers;

[ApiController]
[Route("shipments")]
public sealed class ShipmentsController(
    CreateShipmentCommandHandler handler) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateShipment(
        [FromBody] CreateShipmentCommand command,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(
            command, cancellationToken);

        return Created($"/shipments/{result.Id}", result);
    }
}