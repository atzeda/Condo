namespace Condo.BuildingBlocks.Messaging.Contracts;

public sealed class IntegrationEventEnvelope { public Guid EventId { get; init; } public string EventName { get; init; } = string.Empty; public int EventVersion { get; init; } public DateTime OccurredAtUtc { get; init; } public string Producer { get; init; } = string.Empty; public string? CorrelationId { get; init; } public string? CausationId { get; init; } public Guid AggregateId { get; init; } public string AggregateType { get; init; } = string.Empty; public string Payload { get; init; } = string.Empty; }
