namespace Condo.BuildingBlocks.Messaging.Contracts.IntegrationEvents;

public sealed record PaymentRegisteredIntegrationEvent(
    Guid PaymentId,
    Guid BuildingId,
    Guid UnitId,
    decimal Amount,
    decimal AppliedAmount,
    decimal UnappliedAmount,
    DateTime RegisteredAtUtc);
