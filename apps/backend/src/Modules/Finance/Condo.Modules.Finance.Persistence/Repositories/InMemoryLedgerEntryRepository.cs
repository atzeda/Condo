using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Domain.Ledger;

namespace Condo.Modules.Finance.Persistence.Repositories;

public sealed class InMemoryLedgerEntryRepository(InMemoryFinanceStore store) : ILedgerEntryRepository
{
    public Task AddRangeAsync(IReadOnlyCollection<LedgerEntry> entries, CancellationToken cancellationToken = default)
    {
        store.LedgerEntries.AddRange(entries);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<LedgerEntry>> ListByUnitIdAsync(Guid unitId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<LedgerEntry>>(store.LedgerEntries.Where(x => x.UnitId == unitId).ToList());
}
