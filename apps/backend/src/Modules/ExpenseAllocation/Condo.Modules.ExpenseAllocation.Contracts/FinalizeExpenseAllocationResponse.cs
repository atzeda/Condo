namespace Condo.Modules.ExpenseAllocation.Contracts;

public sealed record FinalizeExpenseAllocationResponse(
    Guid ExpenseId,
    int AllocationsCreated,
    decimal TotalAllocated
);
