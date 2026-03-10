using Condo.Modules.ExpenseAllocation.Application;
using Condo.Modules.ExpenseAllocation.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Condo.Modules.ExpenseAllocation.Infrastructure.Controllers;

[ApiController]
[Route("api/v1/buildings/{buildingId:guid}/expenses")]
public sealed class ExpensesController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ExpenseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Create(
        Guid buildingId,
        [FromBody] CreateExpenseRequest request,
        [FromServices] CreateExpenseHandler handler,
        CancellationToken cancellationToken)
    {
        var expense = await handler.Handle(buildingId, request.Title, request.Amount, request.Category, cancellationToken);
        return Ok(expense);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ExpenseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        Guid buildingId,
        [FromServices] ListExpensesByBuildingHandler handler,
        CancellationToken cancellationToken)
    {
        var expenses = await handler.Handle(buildingId, cancellationToken);
        return Ok(expenses);
    }

    [HttpPost("preview-allocation")]
    [ProducesResponseType(typeof(IReadOnlyList<ExpenseAllocationPreviewItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> PreviewAllocation(
        Guid buildingId,
        [FromBody] PreviewExpenseAllocationRequest request,
        [FromServices] PreviewAllocationHandler handler,
        CancellationToken cancellationToken)
    {
        var preview = await handler.Handle(buildingId, request.Amount, cancellationToken);
        return Ok(preview);
    }

    [HttpPost("{expenseId:guid}/finalize-allocation")]
    [ProducesResponseType(typeof(FinalizeExpenseAllocationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FinalizeAllocation(
        Guid buildingId,
        Guid expenseId,
        [FromServices] FinalizeExpenseAllocationHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(buildingId, expenseId, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }
}
