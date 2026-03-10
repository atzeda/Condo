namespace Condo.BuildingBlocks.Persistence.Outbox;

public sealed class OutboxMessage { public Guid Id { get; init; } public string Type { get; init; } = string.Empty; public string Payload { get; init; } = string.Empty; public DateTime OccurredAtUtc { get; init; } public DateTime? ProcessedAtUtc { get; set; } public string? Error { get; set; } }
