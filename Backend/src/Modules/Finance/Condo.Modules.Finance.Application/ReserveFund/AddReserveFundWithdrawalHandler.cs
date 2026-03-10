using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Contracts.ReserveFund;
using Condo.Modules.Finance.Domain.Ledger;
using Condo.Modules.Finance.Domain.ReserveFund;

namespace Condo.Modules.Finance.Application.ReserveFund;

public sealed class AddReserveFundWithdrawalHandler
{
    private readonly IReserveFundTransactionRepository _reserveFundTransactionRepository;
    private readonly ILedgerEntryRepository _ledgerEntryRepository;

    public AddReserveFundWithdrawalHandler(
        IReserveFundTransactionRepository reserveFundTransactionRepository,
        ILedgerEntryRepository ledgerEntryRepository)
    {
        _reserveFundTransactionRepository = reserveFundTransactionRepository;
        _ledgerEntryRepository = ledgerEntryRepository;
    }

    public async Task<ReserveFundTransactionDto?> Handle(Guid buildingId, decimal amount, string? note, CancellationToken cancellationToken)
    {
        var existing = await _reserveFundTransactionRepository.ListByBuildingIdAsync(buildingId, cancellationToken);
        var balance = existing.Sum(x => x.Type == ReserveFundTransactionType.Deposit ? x.Amount : -x.Amount);
        if (balance < amount)
        {
            return null;
        }

        var transaction = ReserveFundTransaction.CreateWithdrawal(buildingId, amount, note);
        await _reserveFundTransactionRepository.AddAsync(transaction, cancellationToken);
        await _ledgerEntryRepository.AddRangeAsync(new[]
        {
            LedgerEntry.Create(buildingId, null, null, null, LedgerEntryType.ReserveFundWithdrawal, string.IsNullOrWhiteSpace(note) ? "Reserve fund withdrawal" : note!, -amount)
        }, cancellationToken);

        return new ReserveFundTransactionDto(transaction.Id, transaction.BuildingId, transaction.Type.ToString(), transaction.Amount, transaction.Note, transaction.CreatedAtUtc);
    }
}
