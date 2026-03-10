namespace Condo.Modules.Finance.Contracts.ReserveFund;

public sealed record ReserveFundTransactionDto(
    Guid Id,
    Guid BuildingId,
    string Type,
    decimal Amount,
    string Note,
    DateTime CreatedAtUtc
);
