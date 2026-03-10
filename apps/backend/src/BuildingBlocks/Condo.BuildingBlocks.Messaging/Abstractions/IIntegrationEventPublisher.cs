namespace Condo.BuildingBlocks.Messaging.Abstractions;

public interface IIntegrationEventPublisher { Task PublishAsync(string topic, string payload, CancellationToken cancellationToken = default); }
