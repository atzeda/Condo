namespace Condo.Modules.Property.Contracts.PropertyUnits;

public sealed record UpdatePropertyUnitRequest(
    string UnitNumber,
    string Type,
    decimal OwnershipShare,
    bool IsClosed
);