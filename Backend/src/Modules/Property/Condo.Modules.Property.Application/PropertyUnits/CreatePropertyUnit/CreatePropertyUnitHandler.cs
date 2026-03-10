using Condo.BuildingBlocks.Application;
using Condo.BuildingBlocks.Application.Common;
using Condo.Modules.Property.Application.Abstractions;
using Condo.Modules.Property.Application.Abstractions.Repositories;
using Condo.Modules.Property.Domain.Buildings;
using Condo.Modules.Property.Domain.PropertyUnits;

namespace Condo.Modules.Property.Application.PropertyUnits.CreatePropertyUnit;

public sealed class CreatePropertyUnitHandler
{
    private readonly IBuildingRepository _buildingRepository;
    private readonly IPropertyUnitRepository _propertyUnitRepository;

    public CreatePropertyUnitHandler(
        IBuildingRepository buildingRepository,
        IPropertyUnitRepository propertyUnitRepository)
    {
        _buildingRepository = buildingRepository;
        _propertyUnitRepository = propertyUnitRepository;
    }

    public async Task<Result<Guid>> Handle(CreatePropertyUnitCommand command, CancellationToken cancellationToken)
    {
        var building = await _buildingRepository.GetByIdAsync(command.BuildingId, cancellationToken);
        if (building is null)
        {
            return Result<Guid>.Failure("Building was not found.");
        }

        var exists = await _propertyUnitRepository.ExistsByBuildingAndUnitNumberAsync(
            command.BuildingId,
            command.UnitNumber,
            cancellationToken);

        if (exists)
        {
            return Result<Guid>.Failure("A unit with the same number already exists in this building.");
        }

        var propertyUnit = PropertyUnit.Create(command.BuildingId, command.UnitNumber, Enum.Parse<PropertyUnitType>(command.Type, ignoreCase: true), command.OwnershipShare);

        propertyUnit.Update(
            propertyUnit.UnitNumber,
            propertyUnit.Type,
            propertyUnit.OwnershipShare,
            command.IsClosed);

        await _propertyUnitRepository.AddAsync(propertyUnit, cancellationToken);

        return Result<Guid>.Success(propertyUnit.Id);
    }
}