namespace Condo.BuildingBlocks.Messaging.Contracts.IntegrationEvents;

public sealed record ExpenseAllocationFinalizedIntegrationEvent(
    Guid ExpenseId,
    Guid BuildingId,
    int AllocationCount,
    decimal TotalAllocatedAmount,
    DateTime FinalizedAtUtc);
