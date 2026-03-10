namespace Condo.Modules.Property.Contracts.Buildings;

public sealed record CreateBuildingRequest(string Name, string BuildingCode, string? AddressLine);
