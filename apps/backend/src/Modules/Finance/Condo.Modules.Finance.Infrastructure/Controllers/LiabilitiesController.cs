using Condo.Modules.Finance.Application.Liabilities;
using Condo.Modules.Finance.Contracts.Liabilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Condo.Modules.Finance.Infrastructure.Controllers;

[ApiController]
public sealed class LiabilitiesController : ControllerBase
{
    [HttpPost("api/v1/buildings/{buildingId:guid}/expenses/{expenseId:guid}/generate-liabilities")]
    [ProducesResponseType(typeof(GenerateLiabilitiesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Generate(
        Guid buildingId,
        Guid expenseId,
        [FromServices] GenerateLiabilitiesFromExpenseHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(buildingId, expenseId, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("api/v1/buildings/{buildingId:guid}/liabilities")]
    [ProducesResponseType(typeof(IReadOnlyList<LiabilityDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListByBuilding(
        Guid buildingId,
        [FromServices] ListLiabilitiesByBuildingHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(buildingId, cancellationToken);
        return Ok(result);
    }

    [HttpGet("api/v1/units/{unitId:guid}/liabilities")]
    [ProducesResponseType(typeof(IReadOnlyList<LiabilityDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListByUnit(
        Guid unitId,
        [FromServices] ListLiabilitiesByUnitHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(unitId, cancellationToken);
        return Ok(result);
    }
}
