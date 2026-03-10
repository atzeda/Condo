using Condo.BuildingBlocks.Authentication.Authorization;
using Condo.Modules.Identity.Application.Invitations.AcceptInvitation;
using Condo.Modules.Identity.Application.Invitations.CreateInvitation;
using Condo.Modules.Identity.Application.Invitations.ListInvitationsByBuilding;
using Condo.Modules.Identity.Contracts.Invitations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Condo.Modules.Identity.Infrastructure.Controllers;

[ApiController]
public sealed class InvitationsController : ControllerBase
{
    [HttpPost("api/v1/buildings/{buildingId:guid}/invitations")]
    [Authorize(Policy = PolicyNames.RequireBuildingManager)]
    [ProducesResponseType(typeof(string), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        Guid buildingId,
        [FromBody] CreateInvitationRequest request,
        [FromServices] CreateInvitationHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new CreateInvitationCommand(buildingId, request.PropertyUnitId, request.Email, request.Role), cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(ListByBuilding), new { buildingId }, result.Value);
    }

    [HttpGet("api/v1/buildings/{buildingId:guid}/invitations")]
    [Authorize(Policy = PolicyNames.RequireBuildingManager)]
    [ProducesResponseType(typeof(IReadOnlyList<InvitationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListByBuilding(
        Guid buildingId,
        [FromServices] ListInvitationsByBuildingHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(buildingId, cancellationToken);
        return Ok(result);
    }
    
}
