using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Domain.Ledger;
using Condo.Modules.Finance.Persistence.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Condo.Modules.Finance.Persistence.Repositories;

public sealed class LedgerEntryRepository : ILedgerEntryRepository
{
    private readonly FinanceDbContext _dbContext;

    public LedgerEntryRepository(FinanceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddRangeAsync(IReadOnlyCollection<LedgerEntry> entries, CancellationToken cancellationToken = default)
    {
        await _dbContext.LedgerEntries.AddRangeAsync(entries, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LedgerEntry>> ListByUnitIdAsync(Guid unitId, CancellationToken cancellationToken = default)
        => await _dbContext.LedgerEntries
            .AsNoTracking()
            .Where(x => x.UnitId == unitId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
}
