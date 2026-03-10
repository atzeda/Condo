using Condo.BuildingBlocks.Authentication.Authorization;
using Condo.Modules.Identity.Application.Assignments.AssignOwnerToUnit;
using Condo.Modules.Identity.Application.Assignments.AssignTenantToUnit;
using Condo.Modules.Identity.Application.Assignments.ListUnitAssignments;
using Condo.Modules.Identity.Contracts.Assignments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Condo.Modules.Identity.Infrastructure.Controllers;

[ApiController]
public sealed class UnitAssignmentsController : ControllerBase
{
    [HttpPost("api/v1/units/{unitId:guid}/assign-owner")]
    [Authorize(Policy = PolicyNames.RequireBuildingManager)]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AssignOwner(
        Guid unitId,
        [FromBody] AssignUnitRequest request,
        [FromServices] AssignOwnerToUnitHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(unitId, request.UserId, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(ListByUnit), new { unitId }, result.Value);
    }

    [HttpPost("api/v1/units/{unitId:guid}/assign-tenant")]
    [Authorize(Policy = PolicyNames.RequireBuildingManager)]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AssignTenant(
        Guid unitId,
        [FromBody] AssignUnitRequest request,
        [FromServices] AssignTenantToUnitHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(unitId, request.UserId, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(ListByUnit), new { unitId }, result.Value);
    }

    [HttpGet("api/v1/units/{unitId:guid}/assignments")]
    [Authorize]
    [ProducesResponseType(typeof(IReadOnlyList<UnitAssignmentDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListByUnit(
        Guid unitId,
        [FromServices] ListUnitAssignmentsHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(unitId, cancellationToken);
        return Ok(result);
    }
}
