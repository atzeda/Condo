using Condo.Modules.Property.Application.Abstractions;
using Condo.Modules.Property.Contracts.PropertyUnits;

namespace Condo.Modules.Property.Application.PropertyUnits.GetPropertyUnitById;

public sealed class GetPropertyUnitByIdHandler
{
    private readonly IPropertyUnitRepository _propertyUnitRepository;

    public GetPropertyUnitByIdHandler(IPropertyUnitRepository propertyUnitRepository)
    {
        _propertyUnitRepository = propertyUnitRepository;
    }

    public async Task<PropertyUnitDto?> Handle(Guid id, CancellationToken cancellationToken)
    {
        var unit = await _propertyUnitRepository.GetByIdAsync(id, cancellationToken);
        if (unit is null)
        {
            return null;
        }

        return new PropertyUnitDto(
            unit.Id,
            unit.BuildingId,
            unit.UnitNumber,
            unit.Type.ToString(),
            unit.OwnershipShare,
            unit.IsClosed);
    }
}