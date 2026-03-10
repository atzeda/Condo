namespace Condo.Modules.Property.Application.PropertyUnits.UpdatePropertyUnit;

public sealed record UpdatePropertyUnitCommand(
    Guid Id,
    string UnitNumber,
    string Type,
    decimal OwnershipShare,
    bool IsClosed
);