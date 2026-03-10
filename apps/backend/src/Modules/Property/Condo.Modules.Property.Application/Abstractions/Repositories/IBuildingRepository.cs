using Condo.Modules.Property.Contracts.Buildings;
using Condo.Modules.Property.Domain.Buildings;

namespace Condo.Modules.Property.Application.Abstractions.Repositories;

public interface IBuildingRepository
{
    Task AddAsync(Building building, CancellationToken cancellationToken = default);
    Task<Building?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BuildingDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsByBuildingCodeAsync(string buildingCode, CancellationToken cancellationToken = default);
    Task<bool> ExistsOtherByBuildingCodeAsync(Guid excludedId, string buildingCode, CancellationToken cancellationToken = default);
    Task UpdateAsync(Building building, CancellationToken cancellationToken = default);
}
