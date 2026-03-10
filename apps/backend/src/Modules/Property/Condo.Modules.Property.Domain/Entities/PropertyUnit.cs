namespace Condo.Modules.Property.Domain.Entities;

public sealed class PropertyUnit
{
    public Guid Id { get; private set; }

    public Guid BuildingId { get; private set; }

    public string UnitNumber { get; private set; }

    public string Type { get; private set; }

    public decimal Area { get; private set; }

    private PropertyUnit() { }

    public PropertyUnit(Guid buildingId, string unitNumber, string type, decimal area)
    {
        Id = Guid.NewGuid();
        BuildingId = buildingId;
        UnitNumber = unitNumber;
        Type = type;
        Area = area;
    }
}