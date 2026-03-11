using Condo.Modules.Orchestration.Application.Abstractions;
using Condo.Modules.Orchestration.Contracts.Billing;

namespace Condo.Modules.Orchestration.Application.Billing;

public sealed class RunExpenseBillingWorkflowHandler
{
    private readonly IExpenseAllocationWorkflowGateway _expenseAllocationWorkflowGateway;
    private readonly ILedgerWorkflowGateway _ledgerWorkflowGateway;

    public RunExpenseBillingWorkflowHandler(
        IExpenseAllocationWorkflowGateway expenseAllocationWorkflowGateway,
        ILedgerWorkflowGateway ledgerWorkflowGateway)
    {
        _expenseAllocationWorkflowGateway = expenseAllocationWorkflowGateway;
        _ledgerWorkflowGateway = ledgerWorkflowGateway;
    }

    public async Task<BillingWorkflowResultDto?> Handle(Guid buildingId, Guid expenseId, CancellationToken cancellationToken)
    {
        var allocation = await _expenseAllocationWorkflowGateway.FinalizeAllocationAsync(buildingId, expenseId, cancellationToken);
        if (allocation is null)
        {
            return null;
        }

        var liabilities = await _ledgerWorkflowGateway.GenerateLiabilitiesAsync(buildingId, expenseId, cancellationToken);
        if (liabilities is null)
        {
            return null;
        }

        return new BillingWorkflowResultDto(
            expenseId,
            allocation.AllocationCount,
            allocation.TotalAllocatedAmount,
            liabilities.LiabilityCount,
            liabilities.TotalAmount,
            liabilities.DueDateUtc);
    }
}
