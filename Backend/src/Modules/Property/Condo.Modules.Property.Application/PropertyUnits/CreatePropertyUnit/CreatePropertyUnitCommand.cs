namespace Condo.Modules.Property.Application.PropertyUnits.CreatePropertyUnit;

public sealed record CreatePropertyUnitCommand(
    Guid BuildingId,
    string UnitNumber,
    string Type,
    decimal OwnershipShare,
    bool IsClosed
);