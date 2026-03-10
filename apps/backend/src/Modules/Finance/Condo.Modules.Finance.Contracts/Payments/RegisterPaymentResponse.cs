namespace Condo.Modules.Finance.Contracts.Payments;

public sealed record RegisterPaymentResponse(
    Guid PaymentId,
    Guid UnitId,
    decimal RequestedAmount,
    decimal AppliedAmount,
    decimal UnappliedAmount,
    int AffectedLiabilitiesCount,
    DateTime CreatedAtUtc
);
