namespace Condo.Modules.Property.Contracts.Buildings;

public sealed record UpdateBuildingRequest(
    string Name,
    string BuildingCode,
    string? AddressLine,
    string? SetupState
);
