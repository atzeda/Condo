using Condo.Modules.Finance.Domain.Ledger;

namespace Condo.Modules.Finance.Application.Abstractions;

public interface ILedgerEntryRepository
{
    Task AddRangeAsync(IReadOnlyCollection<LedgerEntry> entries, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LedgerEntry>> ListByUnitIdAsync(Guid unitId, CancellationToken cancellationToken = default);
}
