using Condo.Modules.Identity.Application.Invitations.AcceptInvitation;
using Condo.Modules.Identity.Contracts.Invitations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Condo.Modules.Identity.Infrastructure.Controllers;

[ApiController]
[Route("api/v1/invitations")]
public sealed class InvitationAcceptanceController : ControllerBase
{
    [HttpPost("{code}/accept")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Accept(
        string code,
        [FromBody] AcceptInvitationRequest request,
        [FromServices] AcceptInvitationHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(code, cancellationToken);
        if (!result.IsSuccess)
        {
            if (string.Equals(result.Error, "Invitation was not found.", StringComparison.Ordinal))
            {
                return NotFound(result.Error);
            }
            return BadRequest(result.Error);
        }

        return Ok(result);
    }
}
