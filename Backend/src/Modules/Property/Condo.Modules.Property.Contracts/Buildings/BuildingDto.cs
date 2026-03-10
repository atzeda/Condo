namespace Condo.Modules.Property.Contracts.Buildings;

public sealed record BuildingDto(Guid Id, string Name, string BuildingCode, string? AddressLine, string SetupState);
