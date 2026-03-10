using Condo.BuildingBlocks.Domain.Abstractions;
using Condo.BuildingBlocks.Domain.Exceptions;

namespace Condo.Modules.Property.Domain.PropertyUnits;

public sealed class PropertyUnit : Entity
{
    public PropertyUnit(Guid id, Guid buildingId, string unitNumber, PropertyUnitType type, decimal ownershipShare, bool isClosed)
    {
        Id = id;
        BuildingId = buildingId;
        UnitNumber = unitNumber;
        Type = type;
        OwnershipShare = ownershipShare;
        IsClosed = isClosed;
    }

    private PropertyUnit() { }
    private PropertyUnit(Guid id, Guid buildingId, string unitNumber, PropertyUnitType type, decimal ownershipShare)
    {
        Id = id; BuildingId = buildingId; UnitNumber = unitNumber; Type = type; OwnershipShare = ownershipShare;
    }
    public Guid BuildingId { get; private set; }
    public string UnitNumber { get; private set; } = string.Empty;
    public PropertyUnitType Type { get; private set; }
    public decimal OwnershipShare { get; private set; }
    public bool IsClosed { get; private set; }
    public static PropertyUnit Create(Guid buildingId, string unitNumber, PropertyUnitType type, decimal ownershipShare)
    {
        if (buildingId == Guid.Empty) throw new DomainRuleViolationException("Building id is required.");
        if (string.IsNullOrWhiteSpace(unitNumber)) throw new DomainRuleViolationException("Unit number is required.");
        if (ownershipShare < 0) throw new DomainRuleViolationException("Ownership share cannot be negative.");
        return new PropertyUnit(Guid.NewGuid(), buildingId, unitNumber.Trim(), type, ownershipShare);
    }
    public void Update(string unitNumber, PropertyUnitType type, decimal ownershipShare, bool isClosed)
    {
        if (string.IsNullOrWhiteSpace(unitNumber)) throw new DomainRuleViolationException("Unit number is required.");
        if (ownershipShare < 0) throw new DomainRuleViolationException("Ownership share cannot be negative.");
        UnitNumber = unitNumber.Trim(); Type = type; OwnershipShare = ownershipShare; IsClosed = isClosed;
    }
}
