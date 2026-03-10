namespace Condo.Modules.Property.Application.Buildings.UpdateBuilding;

public sealed record UpdateBuildingCommand(
    Guid Id,
    string Name,
    string BuildingCode,
    string? AddressLine,
    string? SetupState
);
