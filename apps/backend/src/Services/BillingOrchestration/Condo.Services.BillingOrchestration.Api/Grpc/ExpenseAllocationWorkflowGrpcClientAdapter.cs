using Condo.Contracts.Grpc.ExpenseAllocation;
using Condo.Modules.Orchestration.Application.Abstractions;
using Grpc.Core;

namespace Condo.Services.BillingOrchestration.Api.Grpc;

internal sealed class ExpenseAllocationWorkflowGrpcClientAdapter : IExpenseAllocationWorkflowGateway
{
    private readonly ExpenseAllocationWorkflow.ExpenseAllocationWorkflowClient _client;

    public ExpenseAllocationWorkflowGrpcClientAdapter(ExpenseAllocationWorkflow.ExpenseAllocationWorkflowClient client)
    {
        _client = client;
    }

    public async Task<FinalizeExpenseAllocationSnapshot?> FinalizeAllocationAsync(Guid buildingId, Guid expenseId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _client.FinalizeAllocationAsync(
                new FinalizeAllocationRequest
                {
                    BuildingId = buildingId.ToString(),
                    ExpenseId = expenseId.ToString()
                },
                cancellationToken: cancellationToken);

            return new FinalizeExpenseAllocationSnapshot(
                Guid.Parse(response.ExpenseId),
                response.AllocationsCreated,
                (decimal)response.TotalAllocated);
        }
        catch (RpcException exception) when (exception.StatusCode == StatusCode.NotFound)
        {
            return null;
        }
    }
}
