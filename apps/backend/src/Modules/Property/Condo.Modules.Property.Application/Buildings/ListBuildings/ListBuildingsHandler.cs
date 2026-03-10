using Condo.Modules.Property.Application.Abstractions.Repositories;
using Condo.Modules.Property.Contracts.Buildings;

namespace Condo.Modules.Property.Application.Buildings.ListBuildings;

public sealed class ListBuildingsHandler(IBuildingRepository buildingRepository)
{
    public Task<IReadOnlyList<BuildingDto>> Handle(CancellationToken cancellationToken = default)
    {
        return buildingRepository.ListAsync(cancellationToken);
    }
}
