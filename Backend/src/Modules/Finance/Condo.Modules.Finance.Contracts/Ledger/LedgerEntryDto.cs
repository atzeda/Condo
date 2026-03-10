namespace Condo.Modules.Finance.Contracts.Ledger;

public sealed record LedgerEntryDto(
    Guid Id,
    Guid BuildingId,
    Guid? UnitId,
    Guid? LiabilityId,
    Guid? PaymentId,
    string Type,
    string Description,
    decimal Amount,
    DateTime CreatedAtUtc
);
