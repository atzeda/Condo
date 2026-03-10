using Condo.Modules.ExpenseAllocation.Domain;

namespace Condo.Modules.ExpenseAllocation.Application.Abstractions;

public interface IExpenseAllocationRepository
{
    Task AddRangeAsync(IReadOnlyCollection<ExpenseAllocationRecord> allocations, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExpenseAllocationRecord>> ListByExpenseIdAsync(Guid expenseId, CancellationToken cancellationToken = default);
}
