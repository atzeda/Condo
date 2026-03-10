using Condo.Modules.Finance.Application.Notices;
using Condo.Modules.Finance.Contracts.Notices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Condo.Modules.Finance.Infrastructure.Controllers;

[ApiController]
public sealed class PaymentNoticesController : ControllerBase
{
    [HttpGet("api/v1/buildings/{buildingId:guid}/payment-notices")]
    [ProducesResponseType(typeof(IReadOnlyList<PaymentNoticeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListByBuilding(
        Guid buildingId,
        [FromServices] ListPaymentNoticesByBuildingHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(buildingId, cancellationToken);
        return Ok(result);
    }

    [HttpGet("api/v1/units/{unitId:guid}/payment-notices")]
    [ProducesResponseType(typeof(IReadOnlyList<PaymentNoticeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListByUnit(
        Guid unitId,
        [FromServices] ListPaymentNoticesByUnitHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(unitId, cancellationToken);
        return Ok(result);
    }
}
