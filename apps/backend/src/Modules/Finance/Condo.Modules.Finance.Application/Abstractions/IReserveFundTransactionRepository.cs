using Condo.Modules.Finance.Domain.ReserveFund;

namespace Condo.Modules.Finance.Application.Abstractions;

public interface IReserveFundTransactionRepository
{
    Task AddAsync(ReserveFundTransaction transaction, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ReserveFundTransaction>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default);
}
