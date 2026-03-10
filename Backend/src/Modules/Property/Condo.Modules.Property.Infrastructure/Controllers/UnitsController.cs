using Condo.BuildingBlocks.Authentication.Authorization;
using Condo.Modules.Property.Application.PropertyUnits.GetPropertyUnitById;
using Condo.Modules.Property.Application.PropertyUnits.UpdatePropertyUnit;
using Condo.Modules.Property.Contracts.PropertyUnits;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Condo.Modules.Property.Infrastructure.Controllers;

[ApiController]
[Route("api/v1/units")]
public sealed class UnitsController : ControllerBase
{
    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(PropertyUnitDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        Guid id,
        [FromServices] GetPropertyUnitByIdHandler handler,
        CancellationToken cancellationToken)
    {
        var unit = await handler.Handle(id, cancellationToken);
        return unit is null ? NotFound() : Ok(unit);
    }

    [HttpPatch("{id:guid}")]
    [Authorize(Policy = PolicyNames.RequireBuildingManager)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdatePropertyUnitRequest request,
        [FromServices] UpdatePropertyUnitHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(
            new UpdatePropertyUnitCommand(
                id,
                request.UnitNumber,
                request.Type,
                request.OwnershipShare,
                request.IsClosed),
            cancellationToken);

        if (!result.IsSuccess)
        {
            if (string.Equals(result.Error, "Property unit was not found.", StringComparison.Ordinal))
            {
                return NotFound(result.Error);
            }

            return BadRequest(result.Error);
        }

        return NoContent();
    }
}