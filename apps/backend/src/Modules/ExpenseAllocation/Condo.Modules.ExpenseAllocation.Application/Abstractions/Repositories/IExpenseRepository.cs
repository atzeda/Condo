using Condo.Modules.ExpenseAllocation.Contracts;
using Condo.Modules.ExpenseAllocation.Domain;

namespace Condo.Modules.ExpenseAllocation.Application.Abstractions.Repositories;

public interface IExpenseRepository
{
    Task AddAsync(Expense expense, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExpenseDto>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default);
}
