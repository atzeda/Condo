using Condo.BuildingBlocks.Application.Common;
using Condo.Modules.Property.Application.Abstractions.Repositories;
using Condo.Modules.Property.Domain.Buildings;

namespace Condo.Modules.Property.Application.Buildings.UpdateBuilding;

public sealed class UpdateBuildingHandler
{
    private readonly IBuildingRepository _buildingRepository;

    public UpdateBuildingHandler(IBuildingRepository buildingRepository)
    {
        _buildingRepository = buildingRepository;
    }

    public async Task<Result<Guid>> Handle(UpdateBuildingCommand command, CancellationToken cancellationToken)
    {
        var building = await _buildingRepository.GetByIdAsync(command.Id, cancellationToken);
        if (building is null)
        {
            return Result<Guid>.Failure("Building was not found.");
        }

        var duplicateCodeExists = await _buildingRepository.ExistsOtherByBuildingCodeAsync(
            command.Id,
            command.BuildingCode,
            cancellationToken);

        if (duplicateCodeExists)
        {
            return Result<Guid>.Failure("A building with the same code already exists.");
        }

        building.Update(command.Name, command.BuildingCode, command.AddressLine, command.SetupState);

        await _buildingRepository.UpdateAsync(building, cancellationToken);

        return Result<Guid>.Success(building.Id);
    }
}
