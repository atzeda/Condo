using Condo.BuildingBlocks.Hosting;
using Condo.Contracts.Grpc.ExpenseAllocation;
using Condo.Modules.ExpenseAllocation.Application;
using Grpc.Core;

namespace Condo.Services.ExpenseAllocation.Api.Grpc;

internal sealed class ExpenseAllocationWorkflowGrpcService : ExpenseAllocationWorkflow.ExpenseAllocationWorkflowBase
{
    private readonly FinalizeExpenseAllocationHandler _finalizeExpenseAllocationHandler;

    public ExpenseAllocationWorkflowGrpcService(FinalizeExpenseAllocationHandler finalizeExpenseAllocationHandler)
    {
        _finalizeExpenseAllocationHandler = finalizeExpenseAllocationHandler;
    }

    public override async Task<FinalizeAllocationResponse> FinalizeAllocation(FinalizeAllocationRequest request, ServerCallContext context)
    {
        var buildingId = GrpcContractSerialization.ParseGuid(request.BuildingId, "building_id");
        var expenseId = GrpcContractSerialization.ParseGuid(request.ExpenseId, "expense_id");

        var result = await _finalizeExpenseAllocationHandler.Handle(buildingId, expenseId, context.CancellationToken);
        if (result is null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Expense allocation workflow target was not found."));
        }

        return new FinalizeAllocationResponse
        {
            ExpenseId = result.ExpenseId.ToString(),
            AllocationsCreated = result.AllocationsCreated,
            TotalAllocated = Convert.ToDouble(result.TotalAllocated)
        };
    }
}
