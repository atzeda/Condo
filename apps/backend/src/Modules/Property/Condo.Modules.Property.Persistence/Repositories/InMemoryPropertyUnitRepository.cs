using Condo.Modules.Property.Application.Abstractions;
using Condo.Modules.Property.Contracts.PropertyUnits;
using Condo.Modules.Property.Domain.PropertyUnits;

namespace Condo.Modules.Property.Persistence.Repositories;

public sealed class InMemoryPropertyUnitRepository(InMemoryPropertyStore store) : IPropertyUnitRepository
{
    public Task AddAsync(PropertyUnit unit, CancellationToken cancellationToken = default)
    {
        store.Units.Add(unit);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsByBuildingAndUnitNumberAsync(Guid buildingId, string unitNumber, CancellationToken cancellationToken)
        => Task.FromResult(store.Units.Any(x =>
            x.BuildingId == buildingId &&
            x.UnitNumber.Equals(unitNumber.Trim(), StringComparison.OrdinalIgnoreCase)));

    public Task<bool> ExistsOtherByBuildingAndUnitNumberAsync(Guid buildingId, Guid excludedId, string unitNumber, CancellationToken cancellationToken)
        => Task.FromResult(store.Units.Any(x =>
            x.BuildingId == buildingId &&
            x.Id != excludedId &&
            x.UnitNumber.Equals(unitNumber.Trim(), StringComparison.OrdinalIgnoreCase)));

    public Task<PropertyUnit?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(store.Units.SingleOrDefault(x => x.Id == id));

    public Task<IReadOnlyList<PropertyUnitDto>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken)
    {
        var result = store.Units
            .Where(x => x.BuildingId == buildingId)
            .OrderBy(x => x.UnitNumber)
            .Select(x => new PropertyUnitDto(
                x.Id,
                x.BuildingId,
                x.UnitNumber,
                x.Type.ToString(),
                x.OwnershipShare,
                x.IsClosed))
            .ToList();

        return Task.FromResult<IReadOnlyList<PropertyUnitDto>>(result);
    }

    public Task UpdateAsync(PropertyUnit propertyUnit, CancellationToken cancellationToken)
        => Task.CompletedTask;
}
