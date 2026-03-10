using Condo.Modules.ExpenseAllocation.Application.Abstractions;
using Condo.Modules.ExpenseAllocation.Domain;

namespace Condo.Modules.ExpenseAllocation.Persistence;

public sealed class InMemoryExpenseRepository(InMemoryExpenseStore store) : IExpenseRepository
{
    public Task AddAsync(Expense expense, CancellationToken cancellationToken = default)
    {
        store.Expenses.Add(expense);
        return Task.CompletedTask;
    }

    public Task<Expense?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(store.Expenses.SingleOrDefault(x => x.Id == id));

    public Task<IReadOnlyList<Expense>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Expense>>(store.Expenses.Where(x => x.BuildingId == buildingId).OrderByDescending(x => x.CreatedAtUtc).ToList());
}
