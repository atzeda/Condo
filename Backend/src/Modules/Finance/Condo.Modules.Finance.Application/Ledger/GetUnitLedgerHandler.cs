using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Contracts.Ledger;

namespace Condo.Modules.Finance.Application.Ledger;

public sealed class GetUnitLedgerHandler
{
    private readonly ILedgerEntryRepository _ledgerEntryRepository;

    public GetUnitLedgerHandler(ILedgerEntryRepository ledgerEntryRepository)
    {
        _ledgerEntryRepository = ledgerEntryRepository;
    }

    public async Task<IReadOnlyList<LedgerEntryDto>> Handle(Guid unitId, CancellationToken cancellationToken)
    {
        var entries = await _ledgerEntryRepository.ListByUnitIdAsync(unitId, cancellationToken);
        return entries
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new LedgerEntryDto(
                x.Id,
                x.BuildingId,
                x.UnitId,
                x.LiabilityId,
                x.PaymentId,
                x.Type.ToString(),
                x.Description,
                x.Amount,
                x.CreatedAtUtc))
            .ToList();
    }
}
