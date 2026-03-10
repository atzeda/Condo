namespace Condo.Modules.Identity.Contracts.Invitations;

public sealed record CreateInvitationRequest(
    Guid PropertyUnitId,
    string Email,
    string Role);
