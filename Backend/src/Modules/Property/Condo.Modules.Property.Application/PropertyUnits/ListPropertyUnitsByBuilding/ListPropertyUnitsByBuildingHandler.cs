using Condo.Modules.Property.Application.Abstractions;
using Condo.Modules.Property.Contracts.PropertyUnits;

namespace Condo.Modules.Property.Application.PropertyUnits.ListPropertyUnitsByBuilding;

public sealed class ListPropertyUnitsByBuildingHandler
{
    private readonly IPropertyUnitRepository _propertyUnitRepository;

    public ListPropertyUnitsByBuildingHandler(IPropertyUnitRepository propertyUnitRepository)
    {
        _propertyUnitRepository = propertyUnitRepository;
    }

    public Task<IReadOnlyList<PropertyUnitDto>> Handle(Guid buildingId, CancellationToken cancellationToken)
    {
        return _propertyUnitRepository.ListByBuildingIdAsync(buildingId, cancellationToken);
    }
}