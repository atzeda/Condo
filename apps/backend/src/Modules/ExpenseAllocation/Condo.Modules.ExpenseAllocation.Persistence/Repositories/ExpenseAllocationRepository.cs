using Condo.Modules.ExpenseAllocation.Application.Abstractions;
using Condo.Modules.ExpenseAllocation.Domain;
using Microsoft.EntityFrameworkCore;

namespace Condo.Modules.ExpenseAllocation.Persistence.Repositories;

public sealed class ExpenseAllocationRepository : IExpenseAllocationRepository
{
    private readonly ExpenseAllocationDbContext _dbContext;

    public ExpenseAllocationRepository(ExpenseAllocationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddRangeAsync(IReadOnlyCollection<ExpenseAllocationRecord> allocations, CancellationToken cancellationToken = default)
    {
        await _dbContext.ExpenseAllocations.AddRangeAsync(allocations, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ExpenseAllocationRecord>> ListByExpenseIdAsync(Guid expenseId, CancellationToken cancellationToken = default)
        => await _dbContext.ExpenseAllocations
            .AsNoTracking()
            .Where(x => x.ExpenseId == expenseId)
            .OrderBy(x => x.UnitNumber)
            .ToListAsync(cancellationToken);
}
