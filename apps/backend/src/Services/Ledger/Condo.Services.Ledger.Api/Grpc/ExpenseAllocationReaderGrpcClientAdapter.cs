using Condo.BuildingBlocks.Hosting;
using Condo.Contracts.Grpc.ExpenseAllocation;
using Condo.Modules.Finance.Application.Abstractions;
using Grpc.Core;

namespace Condo.Services.Ledger.Api.Grpc;

internal sealed class ExpenseAllocationReaderGrpcClientAdapter : IExpenseAllocationReadService
{
    private readonly ExpenseAllocationReader.ExpenseAllocationReaderClient _client;

    public ExpenseAllocationReaderGrpcClientAdapter(ExpenseAllocationReader.ExpenseAllocationReaderClient client)
    {
        _client = client;
    }

    public async Task<ExpenseSnapshot?> GetExpenseByIdAsync(Guid expenseId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _client.GetExpenseAsync(
                new GetExpenseRequest { ExpenseId = expenseId.ToString() },
                cancellationToken: cancellationToken);

            return new ExpenseSnapshot(
                Guid.Parse(response.ExpenseId),
                Guid.Parse(response.BuildingId),
                response.Title,
                (decimal)response.Amount,
                response.Category,
                GrpcContractSerialization.ParseUtcDateTime(response.CreatedAtUtc, "created_at_utc"));
        }
        catch (RpcException exception) when (exception.StatusCode == StatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task<IReadOnlyList<ExpenseAllocationSnapshot>> ListAllocationsByExpenseIdAsync(Guid expenseId, CancellationToken cancellationToken = default)
    {
        var response = await _client.ListAllocationsByExpenseAsync(
            new ListAllocationsByExpenseRequest { ExpenseId = expenseId.ToString() },
            cancellationToken: cancellationToken);

        return response.Allocations
            .Select(allocation => new ExpenseAllocationSnapshot(
                Guid.Parse(allocation.UnitId),
                allocation.UnitNumber,
                (decimal)allocation.AllocatedAmount))
            .ToList();
    }
}
