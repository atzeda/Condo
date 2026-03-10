using Condo.Modules.Finance.Application.ReserveFund;
using Condo.Modules.Finance.Contracts.ReserveFund;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Condo.Modules.Finance.Infrastructure.Controllers;

[ApiController]
public sealed class ReserveFundController : ControllerBase
{
    [HttpGet("api/v1/buildings/{buildingId:guid}/reserve-fund")]
    [ProducesResponseType(typeof(ReserveFundBalanceDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBalance(
        Guid buildingId,
        [FromServices] GetReserveFundBalanceHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(buildingId, cancellationToken);
        return Ok(result);
    }

    [HttpGet("api/v1/buildings/{buildingId:guid}/reserve-fund/transactions")]
    [ProducesResponseType(typeof(IReadOnlyList<ReserveFundTransactionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListTransactions(
        Guid buildingId,
        [FromServices] ListReserveFundTransactionsHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(buildingId, cancellationToken);
        return Ok(result);
    }

    [HttpPost("api/v1/buildings/{buildingId:guid}/reserve-fund/deposits")]
    [ProducesResponseType(typeof(ReserveFundTransactionDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Deposit(
        Guid buildingId,
        [FromBody] CreateReserveFundTransactionRequest request,
        [FromServices] AddReserveFundDepositHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(buildingId, request.Amount, request.Note, cancellationToken);
        return Ok(result);
    }

    [HttpPost("api/v1/buildings/{buildingId:guid}/reserve-fund/withdrawals")]
    [ProducesResponseType(typeof(ReserveFundTransactionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Withdraw(
        Guid buildingId,
        [FromBody] CreateReserveFundTransactionRequest request,
        [FromServices] AddReserveFundWithdrawalHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(buildingId, request.Amount, request.Note, cancellationToken);
        return result is null ? BadRequest("Insufficient reserve fund balance.") : Ok(result);
    }
}
