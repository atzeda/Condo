namespace Condo.Modules.Finance.Contracts.Liabilities;

public sealed record LiabilityDto(
    Guid Id,
    Guid BuildingId,
    Guid ExpenseId,
    Guid UnitId,
    Guid? UserId,
    string ChargeTarget,
    string UnitNumber,
    decimal OriginalAmount,
    decimal RemainingAmount,
    string Status,
    DateTime DueDateUtc,
    DateTime CreatedAtUtc
);
