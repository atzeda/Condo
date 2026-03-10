using Condo.Modules.Finance.Application.Ledger;
using Condo.Modules.Finance.Application.Payments;
using Condo.Modules.Finance.Contracts.Ledger;
using Condo.Modules.Finance.Contracts.Payments;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Condo.Modules.Finance.Infrastructure.Controllers;

[ApiController]
public sealed class LedgerController : ControllerBase
{
    [HttpGet("api/v1/units/{unitId:guid}/ledger")]
    [ProducesResponseType(typeof(IReadOnlyList<LedgerEntryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUnitLedger(
        Guid unitId,
        [FromServices] GetUnitLedgerHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(unitId, cancellationToken);
        return Ok(result);
    }

    [HttpPost("api/v1/units/{unitId:guid}/payments")]
    [ProducesResponseType(typeof(RegisterPaymentResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> RegisterPayment(
        Guid unitId,
        [FromBody] RegisterPaymentRequest request,
        [FromServices] RegisterPaymentHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(request.BuildingId, unitId, request.Amount, request.Note, cancellationToken);
        return Ok(result);
    }
}
