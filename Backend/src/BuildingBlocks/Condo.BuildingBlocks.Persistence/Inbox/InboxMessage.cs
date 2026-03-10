namespace Condo.BuildingBlocks.Persistence.Inbox;

public sealed class InboxMessage { public Guid Id { get; init; } public DateTime ProcessedAtUtc { get; init; } public string ConsumerName { get; init; } = string.Empty; }
