using Condo.Modules.Identity.Contracts.Memberships;
using Condo.Modules.Identity.Domain.Memberships;

namespace Condo.Modules.Identity.Application.Abstractions.Repositories;

public interface IBuildingMembershipRepository
{
    Task AddAsync(BuildingMembership membership, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid buildingId, Guid userId, BuildingRole role, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BuildingMembershipDto>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default);
}
