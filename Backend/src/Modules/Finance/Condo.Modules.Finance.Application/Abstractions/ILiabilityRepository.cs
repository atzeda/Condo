using Condo.Modules.Finance.Domain.Liabilities;

namespace Condo.Modules.Finance.Application.Abstractions;

public interface ILiabilityRepository
{
    Task AddRangeAsync(IReadOnlyCollection<Liability> liabilities, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Liability>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Liability>> ListByUnitIdAsync(Guid unitId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Liability>> ListOpenByUnitIdAsync(Guid unitId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Liability>> ListByExpenseIdAsync(Guid expenseId, CancellationToken cancellationToken = default);
    Task UpdateRangeAsync(IReadOnlyCollection<Liability> liabilities, CancellationToken cancellationToken = default);
}
