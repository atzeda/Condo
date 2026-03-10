using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Contracts.ReserveFund;

namespace Condo.Modules.Finance.Application.ReserveFund;

public sealed class ListReserveFundTransactionsHandler
{
    private readonly IReserveFundTransactionRepository _reserveFundTransactionRepository;

    public ListReserveFundTransactionsHandler(IReserveFundTransactionRepository reserveFundTransactionRepository)
    {
        _reserveFundTransactionRepository = reserveFundTransactionRepository;
    }

    public async Task<IReadOnlyList<ReserveFundTransactionDto>> Handle(Guid buildingId, CancellationToken cancellationToken)
    {
        var transactions = await _reserveFundTransactionRepository.ListByBuildingIdAsync(buildingId, cancellationToken);
        return transactions
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new ReserveFundTransactionDto(x.Id, x.BuildingId, x.Type.ToString(), x.Amount, x.Note, x.CreatedAtUtc))
            .ToList();
    }
}
