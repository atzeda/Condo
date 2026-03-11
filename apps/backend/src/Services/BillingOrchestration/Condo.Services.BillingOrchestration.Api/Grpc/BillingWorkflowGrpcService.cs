using Condo.BuildingBlocks.Hosting;
using Condo.Contracts.Grpc.BillingOrchestration;
using Condo.Modules.Orchestration.Application.Billing;
using Grpc.Core;

namespace Condo.Services.BillingOrchestration.Api.Grpc;

internal sealed class BillingWorkflowGrpcService : BillingWorkflow.BillingWorkflowBase
{
    private readonly RunExpenseBillingWorkflowHandler _runExpenseBillingWorkflowHandler;

    public BillingWorkflowGrpcService(RunExpenseBillingWorkflowHandler runExpenseBillingWorkflowHandler)
    {
        _runExpenseBillingWorkflowHandler = runExpenseBillingWorkflowHandler;
    }

    public override async Task<RunExpenseBillingWorkflowResponse> RunExpenseBillingWorkflow(RunExpenseBillingWorkflowRequest request, ServerCallContext context)
    {
        var buildingId = GrpcContractSerialization.ParseGuid(request.BuildingId, "building_id");
        var expenseId = GrpcContractSerialization.ParseGuid(request.ExpenseId, "expense_id");

        var result = await _runExpenseBillingWorkflowHandler.Handle(buildingId, expenseId, context.CancellationToken);
        if (result is null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Billing workflow target was not found."));
        }

        return new RunExpenseBillingWorkflowResponse
        {
            ExpenseId = result.ExpenseId.ToString(),
            AllocationCount = result.AllocationCount,
            AllocatedAmount = Convert.ToDouble(result.AllocatedAmount),
            LiabilityCount = result.LiabilityCount,
            LiabilityAmount = Convert.ToDouble(result.LiabilityAmount),
            DueDateUtc = GrpcContractSerialization.FormatUtcDateTime(result.DueDateUtc)
        };
    }
}
