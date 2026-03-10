namespace Condo.Modules.Finance.Contracts.ReserveFund;

public sealed record ReserveFundBalanceDto(
    Guid BuildingId,
    decimal CurrentBalance,
    int TransactionsCount
);
