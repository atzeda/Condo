using Condo.Modules.ExpenseAllocation.Application.Abstractions;
using Condo.Modules.ExpenseAllocation.Domain;

namespace Condo.Modules.ExpenseAllocation.Persistence;

public sealed class InMemoryExpenseAllocationRepository(InMemoryExpenseStore store) : IExpenseAllocationRepository
{
    public Task AddRangeAsync(IReadOnlyCollection<ExpenseAllocationRecord> allocations, CancellationToken cancellationToken = default)
    {
        store.Allocations.AddRange(allocations);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<ExpenseAllocationRecord>> ListByExpenseIdAsync(Guid expenseId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<ExpenseAllocationRecord>>(
            store.Allocations.Where(x => x.ExpenseId == expenseId).ToList());
}