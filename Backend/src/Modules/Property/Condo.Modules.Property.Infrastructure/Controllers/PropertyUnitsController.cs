using Condo.BuildingBlocks.Authentication.Authorization;
using Condo.Modules.Property.Application.PropertyUnits.CreatePropertyUnit;
using Condo.Modules.Property.Application.PropertyUnits.ListPropertyUnitsByBuilding;
using Condo.Modules.Property.Contracts.PropertyUnits;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Condo.Modules.Property.Infrastructure.Controllers;

[ApiController]
[Route("api/v1/buildings/{buildingId:guid}/units")]
public sealed class PropertyUnitsController : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PolicyNames.RequireBuildingManager)]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(
        Guid buildingId,
        [FromBody] CreatePropertyUnitRequest request,
        [FromServices] CreatePropertyUnitHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(
            new CreatePropertyUnitCommand(
                buildingId,
                request.UnitNumber,
                request.Type,
                request.OwnershipShare,
                request.IsClosed),
            cancellationToken);

        if (!result.IsSuccess)
        {
            if (string.Equals(result.Error, "Building was not found.", StringComparison.Ordinal))
            {
                return NotFound(result.Error);
            }

            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(ListByBuilding), new { buildingId }, result.Value);
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(IReadOnlyList<PropertyUnitDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListByBuilding(
        Guid buildingId,
        [FromServices] ListPropertyUnitsByBuildingHandler handler,
        CancellationToken cancellationToken)
    {
        var units = await handler.Handle(buildingId, cancellationToken);
        return Ok(units);
    }
}