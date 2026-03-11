using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Domain.Liabilities;
using Condo.Modules.Finance.Persistence.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Condo.Modules.Finance.Persistence.Repositories;

public sealed class LiabilityRepository : ILiabilityRepository
{
    private readonly FinanceDbContext _dbContext;

    public LiabilityRepository(FinanceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddRangeAsync(IReadOnlyCollection<Liability> liabilities, CancellationToken cancellationToken = default)
    {
        await _dbContext.Liabilities.AddRangeAsync(liabilities, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Liability>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default)
        => await _dbContext.Liabilities
            .AsNoTracking()
            .Where(x => x.BuildingId == buildingId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Liability>> ListByUnitIdAsync(Guid unitId, CancellationToken cancellationToken = default)
        => await _dbContext.Liabilities
            .AsNoTracking()
            .Where(x => x.UnitId == unitId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Liability>> ListOpenByUnitIdAsync(Guid unitId, CancellationToken cancellationToken = default)
        => await _dbContext.Liabilities
            .Where(x => x.UnitId == unitId && x.Status != LiabilityStatus.Paid)
            .OrderBy(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Liability>> ListByExpenseIdAsync(Guid expenseId, CancellationToken cancellationToken = default)
        => await _dbContext.Liabilities
            .AsNoTracking()
            .Where(x => x.ExpenseId == expenseId)
            .ToListAsync(cancellationToken);

    public async Task UpdateRangeAsync(IReadOnlyCollection<Liability> liabilities, CancellationToken cancellationToken = default)
    {
        _dbContext.Liabilities.UpdateRange(liabilities);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
