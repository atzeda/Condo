namespace Condo.Modules.Property.Contracts.PropertyUnits;

public sealed record PropertyUnitDto(
    Guid Id,
    Guid BuildingId,
    string UnitNumber,
    string Type,
    decimal OwnershipShare,
    bool IsClosed
);