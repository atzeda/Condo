namespace Condo.Modules.Property.Contracts.PropertyUnits;

public sealed record CreatePropertyUnitRequest(
    string UnitNumber,
    string Type,
    decimal OwnershipShare,
    bool IsClosed
);