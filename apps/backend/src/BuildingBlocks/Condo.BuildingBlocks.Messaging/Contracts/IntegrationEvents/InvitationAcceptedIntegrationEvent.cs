namespace Condo.BuildingBlocks.Messaging.Contracts.IntegrationEvents;

public sealed record InvitationAcceptedIntegrationEvent(
    Guid InvitationId,
    Guid BuildingId,
    Guid UserId,
    Guid? UnitId,
    string Role,
    DateTime AcceptedAtUtc);
