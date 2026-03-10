using Condo.Modules.Property.Contracts.PropertyUnits;
using Condo.Modules.Property.Domain.PropertyUnits;

namespace Condo.Modules.Property.Application.Abstractions;

public interface IPropertyUnitRepository
{
    Task AddAsync(PropertyUnit propertyUnit, CancellationToken cancellationToken);
    Task<PropertyUnit?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<PropertyUnitDto>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken);
    Task<bool> ExistsByBuildingAndUnitNumberAsync(Guid buildingId, string unitNumber, CancellationToken cancellationToken);
    Task<bool> ExistsOtherByBuildingAndUnitNumberAsync(Guid buildingId, Guid excludedId, string unitNumber, CancellationToken cancellationToken);
    Task UpdateAsync(PropertyUnit propertyUnit, CancellationToken cancellationToken);
}
