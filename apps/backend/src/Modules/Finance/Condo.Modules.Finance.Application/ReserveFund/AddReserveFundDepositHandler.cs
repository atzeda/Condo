using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Contracts.ReserveFund;
using Condo.Modules.Finance.Domain.Ledger;
using Condo.Modules.Finance.Domain.ReserveFund;

namespace Condo.Modules.Finance.Application.ReserveFund;

public sealed class AddReserveFundDepositHandler
{
    private readonly IReserveFundTransactionRepository _reserveFundTransactionRepository;
    private readonly ILedgerEntryRepository _ledgerEntryRepository;

    public AddReserveFundDepositHandler(
        IReserveFundTransactionRepository reserveFundTransactionRepository,
        ILedgerEntryRepository ledgerEntryRepository)
    {
        _reserveFundTransactionRepository = reserveFundTransactionRepository;
        _ledgerEntryRepository = ledgerEntryRepository;
    }

    public async Task<ReserveFundTransactionDto> Handle(Guid buildingId, decimal amount, string? note, CancellationToken cancellationToken)
    {
        var transaction = ReserveFundTransaction.CreateDeposit(buildingId, amount, note);
        await _reserveFundTransactionRepository.AddAsync(transaction, cancellationToken);
        await _ledgerEntryRepository.AddRangeAsync(new[]
        {
            LedgerEntry.Create(buildingId, null, null, null, LedgerEntryType.ReserveFundDeposit, string.IsNullOrWhiteSpace(note) ? "Reserve fund deposit" : note!, amount)
        }, cancellationToken);

        return new ReserveFundTransactionDto(transaction.Id, transaction.BuildingId, transaction.Type.ToString(), transaction.Amount, transaction.Note, transaction.CreatedAtUtc);
    }
}
