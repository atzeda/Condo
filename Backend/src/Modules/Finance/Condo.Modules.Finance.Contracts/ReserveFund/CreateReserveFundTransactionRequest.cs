namespace Condo.Modules.Finance.Contracts.ReserveFund;

public sealed record CreateReserveFundTransactionRequest(
    decimal Amount,
    string? Note
);
