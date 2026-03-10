namespace Condo.Modules.Finance.Contracts.Notices;

public sealed record PaymentNoticeDto(
    Guid LiabilityId,
    Guid BuildingId,
    Guid ExpenseId,
    Guid UnitId,
    Guid? UserId,
    string UnitNumber,
    string ChargeTarget,
    decimal OriginalAmount,
    decimal RemainingAmount,
    string Status,
    DateTime DueDateUtc,
    DateTime CreatedAtUtc
);
