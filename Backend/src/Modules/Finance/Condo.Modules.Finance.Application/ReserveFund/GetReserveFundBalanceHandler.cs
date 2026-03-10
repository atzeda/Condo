using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Contracts.ReserveFund;
using Condo.Modules.Finance.Domain.ReserveFund;

namespace Condo.Modules.Finance.Application.ReserveFund;

public sealed class GetReserveFundBalanceHandler
{
    private readonly IReserveFundTransactionRepository _reserveFundTransactionRepository;

    public GetReserveFundBalanceHandler(IReserveFundTransactionRepository reserveFundTransactionRepository)
    {
        _reserveFundTransactionRepository = reserveFundTransactionRepository;
    }

    public async Task<ReserveFundBalanceDto> Handle(Guid buildingId, CancellationToken cancellationToken)
    {
        var transactions = await _reserveFundTransactionRepository.ListByBuildingIdAsync(buildingId, cancellationToken);
        var balance = transactions.Sum(x => x.Type == ReserveFundTransactionType.Deposit ? x.Amount : -x.Amount);
        return new ReserveFundBalanceDto(buildingId, balance, transactions.Count);
    }
}
