using Condo.Modules.Identity.Application.Abstractions.Repositories;
using Condo.Modules.Identity.Contracts.Memberships;

namespace Condo.Modules.Identity.Application.Memberships.ListBuildingMemberships;

public sealed class ListBuildingMembershipsHandler
{
    private readonly IBuildingMembershipRepository _buildingMembershipRepository;

    public ListBuildingMembershipsHandler(IBuildingMembershipRepository buildingMembershipRepository)
    {
        _buildingMembershipRepository = buildingMembershipRepository;
    }

    public Task<IReadOnlyList<BuildingMembershipDto>> Handle(Guid buildingId, CancellationToken cancellationToken)
        => _buildingMembershipRepository.ListByBuildingIdAsync(buildingId, cancellationToken);
}
