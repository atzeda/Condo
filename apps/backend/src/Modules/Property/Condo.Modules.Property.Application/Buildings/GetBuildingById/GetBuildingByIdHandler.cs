using Condo.Modules.Property.Application.Abstractions.Repositories;
using Condo.Modules.Property.Contracts.Buildings;

namespace Condo.Modules.Property.Application.Buildings.GetBuildingById;

public sealed class GetBuildingByIdHandler(IBuildingRepository buildingRepository)
{
    public async Task<BuildingDto?> Handle(GetBuildingByIdQuery query, CancellationToken cancellationToken = default)
    {
        var building = await buildingRepository.GetByIdAsync(query.BuildingId, cancellationToken);
        return building is null ? null : new BuildingDto(building.Id, building.Name, building.BuildingCode, building.AddressLine, building.SetupState.ToString());
    }
}
