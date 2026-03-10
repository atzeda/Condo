using Condo.BuildingBlocks.Application.Common;
using Condo.Modules.Property.Application.Abstractions;
using Condo.Modules.Property.Domain.PropertyUnits;

namespace Condo.Modules.Property.Application.PropertyUnits.UpdatePropertyUnit;

public sealed class UpdatePropertyUnitHandler
{
    private readonly IPropertyUnitRepository _propertyUnitRepository;

    public UpdatePropertyUnitHandler(IPropertyUnitRepository propertyUnitRepository)
    {
        _propertyUnitRepository = propertyUnitRepository;
    }

    public async Task<Result<Guid>> Handle(UpdatePropertyUnitCommand command, CancellationToken cancellationToken)
    {
        var propertyUnit = await _propertyUnitRepository.GetByIdAsync(command.Id, cancellationToken);
        if (propertyUnit is null)
        {
            return Result<Guid>.Failure("Property unit was not found.");
        }

        var duplicateUnitExists = await _propertyUnitRepository.ExistsOtherByBuildingAndUnitNumberAsync(
            propertyUnit.BuildingId,
            propertyUnit.Id,
            command.UnitNumber,
            cancellationToken);

        if (duplicateUnitExists)
        {
            return Result<Guid>.Failure("A unit with the same number already exists in this building.");
        }

        propertyUnit.Update(
            command.UnitNumber,
            Enum.Parse<PropertyUnitType>(command.Type, ignoreCase: true),
            command.OwnershipShare,
            command.IsClosed);

        await _propertyUnitRepository.UpdateAsync(propertyUnit, cancellationToken);

        return Result<Guid>.Success(propertyUnit.Id);
    }
}
