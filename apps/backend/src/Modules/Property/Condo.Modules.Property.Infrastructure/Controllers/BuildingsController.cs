using Condo.BuildingBlocks.Authentication.Authorization;
using Condo.Modules.Property.Application.Buildings.CreateBuilding;
using Condo.Modules.Property.Application.Buildings.GetBuildingById;
using Condo.Modules.Property.Application.Buildings.ListBuildings;
using Condo.Modules.Property.Application.Buildings.UpdateBuilding;
using Condo.Modules.Property.Contracts.Buildings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Condo.Modules.Property.Infrastructure.Controllers;

[ApiController]
[Route("api/v1/buildings")]
public sealed class BuildingsController(CreateBuildingHandler createBuildingHandler, GetBuildingByIdHandler getBuildingByIdHandler) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PolicyNames.RequireBuildingManager)]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateBuildingRequest request, CancellationToken cancellationToken)
    {
        var result = await createBuildingHandler.Handle(new CreateBuildingCommand(request.Name, request.BuildingCode, request.AddressLine), cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(result.Error);
        }
        return CreatedAtAction(nameof(GetById), new { id = result.Value }, result.Value);
    }

    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(BuildingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var dto = await getBuildingByIdHandler.Handle(new GetBuildingByIdQuery(id), cancellationToken);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(IReadOnlyList<BuildingDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromServices] ListBuildingsHandler handler, CancellationToken cancellationToken)
    {
        var result = await handler.Handle(cancellationToken);
        return Ok(result);
    }

    [HttpPatch("{id:guid}")]
    [Authorize(Policy = PolicyNames.RequireBuildingManager)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateBuildingRequest request,
        [FromServices] UpdateBuildingHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(
            new UpdateBuildingCommand(
                id,
                request.Name,
                request.BuildingCode,
                request.AddressLine,
                request.SetupState),
            cancellationToken);

        if (!result.IsSuccess)
        {
            if (string.Equals(result.Error, "Building was not found.", StringComparison.Ordinal))
            {
                return NotFound(result.Error);
            }

            return BadRequest(result.Error);
        }

        return NoContent();
    }
}
