namespace Condo.Modules.Finance.Contracts.Payments;

public sealed record RegisterPaymentRequest(
    Guid BuildingId,
    decimal Amount,
    string? Note
);
