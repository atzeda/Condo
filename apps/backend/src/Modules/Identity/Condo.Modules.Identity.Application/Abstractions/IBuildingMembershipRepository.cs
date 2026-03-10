using Condo.Modules.Identity.Contracts.Memberships;
using Condo.Modules.Identity.Domain.Invitations;
using Condo.Modules.Identity.Domain.Memberships;

namespace Condo.Modules.Identity.Application.Abstractions;

public interface IBuildingMembershipRepository
{
    Task AddAsync(BuildingMembership membership, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid buildingId, string email, InvitationRole role, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BuildingMembershipDto>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default);
}
