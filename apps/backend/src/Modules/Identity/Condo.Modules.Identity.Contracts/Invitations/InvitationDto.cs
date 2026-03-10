namespace Condo.Modules.Identity.Contracts.Invitations;

public sealed record InvitationDto(
    Guid Id,
    Guid BuildingId,
    Guid PropertyUnitId,
    string Email,
    string Role,
    string Code,
    string Status,
    DateTime CreatedAtUtc,
    DateTime ExpiresAtUtc,
    DateTime? AcceptedAtUtc);
