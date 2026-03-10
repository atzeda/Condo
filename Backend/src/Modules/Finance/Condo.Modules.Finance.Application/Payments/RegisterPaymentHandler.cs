using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Contracts.Payments;
using Condo.Modules.Finance.Domain.Ledger;
using Condo.Modules.Finance.Domain.Payments;

namespace Condo.Modules.Finance.Application.Payments;

public sealed class RegisterPaymentHandler
{
    private readonly ILiabilityRepository _liabilityRepository;
    private readonly ILedgerEntryRepository _ledgerEntryRepository;
    private readonly IPaymentTransactionRepository _paymentTransactionRepository;

    public RegisterPaymentHandler(
        ILiabilityRepository liabilityRepository,
        ILedgerEntryRepository ledgerEntryRepository,
        IPaymentTransactionRepository paymentTransactionRepository)
    {
        _liabilityRepository = liabilityRepository;
        _ledgerEntryRepository = ledgerEntryRepository;
        _paymentTransactionRepository = paymentTransactionRepository;
    }

    public async Task<RegisterPaymentResponse> Handle(Guid buildingId, Guid unitId, decimal amount, string? note, CancellationToken cancellationToken)
    {
        var payment = PaymentTransaction.Create(buildingId, unitId, amount, note);
        var openLiabilities = (await _liabilityRepository.ListOpenByUnitIdAsync(unitId, cancellationToken))
            .OrderBy(x => x.CreatedAtUtc)
            .ToList();

        decimal remainingToAllocate = amount;
        var affectedCount = 0;
        var ledgerEntries = new List<LedgerEntry>();

        foreach (var liability in openLiabilities)
        {
            if (remainingToAllocate <= 0m) break;

            var applied = liability.ApplyPayment(remainingToAllocate);
            if (applied <= 0m) continue;

            affectedCount++;
            remainingToAllocate = decimal.Round(remainingToAllocate - applied, 2, MidpointRounding.AwayFromZero);

            ledgerEntries.Add(LedgerEntry.Create(
                buildingId,
                unitId,
                liability.Id,
                payment.Id,
                LedgerEntryType.Payment,
                string.IsNullOrWhiteSpace(note) ? "Manual payment registration" : note!,
                -applied));
        }

        await _paymentTransactionRepository.AddAsync(payment, cancellationToken);
        await _liabilityRepository.UpdateRangeAsync(openLiabilities, cancellationToken);
        await _ledgerEntryRepository.AddRangeAsync(ledgerEntries, cancellationToken);

        var appliedAmount = decimal.Round(amount - remainingToAllocate, 2, MidpointRounding.AwayFromZero);
        return new RegisterPaymentResponse(payment.Id, unitId, amount, appliedAmount, remainingToAllocate, affectedCount, payment.CreatedAtUtc);
    }
}
