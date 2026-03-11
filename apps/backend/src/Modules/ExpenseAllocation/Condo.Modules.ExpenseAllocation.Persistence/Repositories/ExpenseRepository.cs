using Condo.Modules.ExpenseAllocation.Application.Abstractions;
using Condo.Modules.ExpenseAllocation.Domain;
using Microsoft.EntityFrameworkCore;

namespace Condo.Modules.ExpenseAllocation.Persistence.Repositories;

public sealed class ExpenseRepository : IExpenseRepository
{
    private readonly ExpenseAllocationDbContext _dbContext;

    public ExpenseRepository(ExpenseAllocationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Expense expense, CancellationToken cancellationToken = default)
    {
        await _dbContext.Expenses.AddAsync(expense, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<Expense?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _dbContext.Expenses
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Expense>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default)
        => await _dbContext.Expenses
            .AsNoTracking()
            .Where(x => x.BuildingId == buildingId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
}
