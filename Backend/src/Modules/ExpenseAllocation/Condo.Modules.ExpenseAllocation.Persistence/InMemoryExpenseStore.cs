using Condo.Modules.ExpenseAllocation.Domain;

namespace Condo.Modules.ExpenseAllocation.Persistence;

public sealed class InMemoryExpenseStore
{
    public List<Expense> Expenses { get; } = new();
    public List<ExpenseAllocationRecord> Allocations { get; } = new();
}