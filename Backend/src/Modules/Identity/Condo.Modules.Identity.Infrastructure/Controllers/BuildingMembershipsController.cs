using Condo.BuildingBlocks.Authentication.Authorization;
using Condo.Modules.Identity.Application.Memberships.ListBuildingMemberships;
using Condo.Modules.Identity.Contracts.Memberships;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Condo.Modules.Identity.Infrastructure.Controllers;

[ApiController]
public sealed class BuildingMembershipsController : ControllerBase
{
    [HttpGet("api/v1/buildings/{buildingId:guid}/memberships")]
    [Authorize(Policy = PolicyNames.RequireBuildingManager)]
    [ProducesResponseType(typeof(IReadOnlyList<BuildingMembershipDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListByBuilding(
        Guid buildingId,
        [FromServices] ListBuildingMembershipsHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(buildingId, cancellationToken);
        return Ok(result);
    }
}
