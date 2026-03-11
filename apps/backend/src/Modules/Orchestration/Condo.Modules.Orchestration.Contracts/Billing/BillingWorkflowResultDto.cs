namespace Condo.Modules.Orchestration.Contracts.Billing;

public sealed record BillingWorkflowResultDto(
    Guid ExpenseId,
    int AllocationCount,
    decimal AllocatedAmount,
    int LiabilityCount,
    decimal LiabilityAmount,
    DateTime DueDateUtc);
