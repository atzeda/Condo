using Condo.Modules.Orchestration.Application.Billing;
using Condo.Modules.Orchestration.Contracts.Billing;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Condo.Modules.Orchestration.Infrastructure.Controllers;

[ApiController]
public sealed class BillingWorkflowController : ControllerBase
{
    [HttpPost("api/v1/buildings/{buildingId:guid}/expenses/{expenseId:guid}/run-billing-workflow")]
    [ProducesResponseType(typeof(BillingWorkflowResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Run(
        Guid buildingId,
        Guid expenseId,
        [FromServices] RunExpenseBillingWorkflowHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(buildingId, expenseId, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }
}
