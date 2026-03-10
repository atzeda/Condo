using Condo.Modules.ExpenseAllocation.Application.Abstractions.Repositories;
using Condo.Modules.ExpenseAllocation.Contracts;
using Condo.Modules.ExpenseAllocation.Domain;

namespace Condo.Modules.ExpenseAllocation.Persistence.Repositories;

public sealed class InMemoryExpenseRepository(InMemoryExpenseStore store) : IExpenseRepository
{
    public Task AddAsync(Expense expense, CancellationToken cancellationToken = default)
    {
        store.Expenses.Add(expense);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<ExpenseDto>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default)
    {
        var result = store.Expenses
            .Where(x => x.BuildingId == buildingId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new ExpenseDto(x.Id, x.BuildingId, x.Title, x.Amount, x.Category, x.CreatedAtUtc))
            .ToList();

        return Task.FromResult<IReadOnlyList<ExpenseDto>>(result);
    }
}
