namespace Condo.BuildingBlocks.Messaging.Contracts.IntegrationEvents;

public sealed record LiabilitiesGeneratedIntegrationEvent(
    Guid ExpenseId,
    Guid BuildingId,
    int LiabilityCount,
    decimal TotalAmount,
    DateTime DueDateUtc,
    DateTime GeneratedAtUtc);
