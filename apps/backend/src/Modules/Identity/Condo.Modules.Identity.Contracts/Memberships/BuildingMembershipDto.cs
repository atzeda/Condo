namespace Condo.Modules.Identity.Contracts.Memberships;

public sealed record BuildingMembershipDto(
    Guid Id,
    Guid BuildingId,
    Guid UserId,
    string Role,
    DateTime CreatedAtUtc
);
