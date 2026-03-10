using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Domain.ReserveFund;

namespace Condo.Modules.Finance.Persistence.Repositories;

public sealed class InMemoryReserveFundTransactionRepository(InMemoryFinanceStore store) : IReserveFundTransactionRepository
{
    public Task AddAsync(ReserveFundTransaction transaction, CancellationToken cancellationToken = default)
    {
        store.ReserveFundTransactions.Add(transaction);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<ReserveFundTransaction>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<ReserveFundTransaction>>(
            store.ReserveFundTransactions.Where(x => x.BuildingId == buildingId).OrderByDescending(x => x.CreatedAtUtc).ToList());
}
