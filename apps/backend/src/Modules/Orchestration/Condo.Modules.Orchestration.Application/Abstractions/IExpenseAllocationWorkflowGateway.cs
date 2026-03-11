namespace Condo.Modules.Orchestration.Application.Abstractions;

public interface IExpenseAllocationWorkflowGateway
{
    Task<FinalizeExpenseAllocationSnapshot?> FinalizeAllocationAsync(Guid buildingId, Guid expenseId, CancellationToken cancellationToken = default);
}

public sealed record FinalizeExpenseAllocationSnapshot(
    Guid ExpenseId,
    int AllocationCount,
    decimal TotalAllocatedAmount);
