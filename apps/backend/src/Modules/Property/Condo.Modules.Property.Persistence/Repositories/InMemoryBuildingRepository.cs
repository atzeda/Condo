using Condo.Modules.Property.Application.Abstractions.Repositories;
using Condo.Modules.Property.Contracts.Buildings;
using Condo.Modules.Property.Domain.Buildings;

namespace Condo.Modules.Property.Persistence.Repositories;

public sealed class InMemoryBuildingRepository(InMemoryPropertyStore store) : IBuildingRepository
{
    public Task AddAsync(Building building, CancellationToken cancellationToken = default)
    {
        store.Buildings.Add(building);
        return Task.CompletedTask;
    }

    public Task<Building?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(store.Buildings.SingleOrDefault(x => x.Id == id));

    public Task<IReadOnlyList<BuildingDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var result = store.Buildings
            .OrderBy(x => x.Name)
            .Select(x => new BuildingDto(
                x.Id,
                x.Name,
                x.BuildingCode,
                x.AddressLine,
                x.SetupState.ToString()))
            .ToList();

        return Task.FromResult<IReadOnlyList<BuildingDto>>(result);
    }

    public Task<bool> ExistsByBuildingCodeAsync(string buildingCode, CancellationToken cancellationToken = default)
        => Task.FromResult(store.Buildings.Any(x =>
            x.BuildingCode.Equals(buildingCode.Trim(), StringComparison.OrdinalIgnoreCase)));

    public Task<bool> ExistsOtherByBuildingCodeAsync(Guid excludedId, string buildingCode, CancellationToken cancellationToken = default)
        => Task.FromResult(store.Buildings.Any(x =>
            x.Id != excludedId && x.BuildingCode.Equals(buildingCode.Trim(), StringComparison.OrdinalIgnoreCase)));

    public Task UpdateAsync(Building building, CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}
