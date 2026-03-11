namespace Condo.BuildingBlocks.Messaging.Contracts.IntegrationEvents;

public sealed record ExpenseCreatedIntegrationEvent(
    Guid ExpenseId,
    Guid BuildingId,
    string Title,
    decimal Amount,
    string Category,
    DateTime CreatedAtUtc);
