using Condo.BuildingBlocks.Application.Common;
using Condo.Modules.Property.Application.Abstractions.Repositories;
using Condo.Modules.Property.Domain.Buildings;

namespace Condo.Modules.Property.Application.Buildings.CreateBuilding;

public sealed class CreateBuildingHandler
{
    private readonly IBuildingRepository _buildingRepository;

    public CreateBuildingHandler(IBuildingRepository buildingRepository)
    {
        _buildingRepository = buildingRepository;
    }

    public async Task<Result<Guid>> Handle(CreateBuildingCommand command, CancellationToken cancellationToken)
    {
        var exists = await _buildingRepository.ExistsByBuildingCodeAsync(command.BuildingCode, cancellationToken);
        if (exists)
        {
            return Result<Guid>.Failure("A building with the same code already exists.");
        }

        var building = Building.Create(command.Name, command.BuildingCode, command.AddressLine);

        await _buildingRepository.AddAsync(building, cancellationToken);

        return Result<Guid>.Success(building.Id);
    }
}