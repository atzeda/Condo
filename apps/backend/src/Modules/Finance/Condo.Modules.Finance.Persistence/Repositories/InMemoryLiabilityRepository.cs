using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Domain.Liabilities;

namespace Condo.Modules.Finance.Persistence.Repositories;

public sealed class InMemoryLiabilityRepository(InMemoryFinanceStore store) : ILiabilityRepository
{
    public Task AddRangeAsync(IReadOnlyCollection<Liability> liabilities, CancellationToken cancellationToken = default)
    {
        store.Liabilities.AddRange(liabilities);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Liability>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Liability>>(store.Liabilities.Where(x => x.BuildingId == buildingId).ToList());

    public Task<IReadOnlyList<Liability>> ListByUnitIdAsync(Guid unitId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Liability>>(store.Liabilities.Where(x => x.UnitId == unitId).ToList());

    public Task<IReadOnlyList<Liability>> ListOpenByUnitIdAsync(Guid unitId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Liability>>(store.Liabilities.Where(x => x.UnitId == unitId && x.Status != LiabilityStatus.Paid).ToList());

    public Task<IReadOnlyList<Liability>> ListByExpenseIdAsync(Guid expenseId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Liability>>(store.Liabilities.Where(x => x.ExpenseId == expenseId).ToList());

    public Task UpdateRangeAsync(IReadOnlyCollection<Liability> liabilities, CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}
