namespace Condo.Modules.Identity.Application.Invitations.CreateInvitation;

public sealed record CreateInvitationCommand(
    Guid BuildingId,
    Guid PropertyUnitId,
    string Email,
    string Role);
