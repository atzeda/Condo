using Condo.BuildingBlocks.Domain.Abstractions;
using Condo.Modules.Identity.Domain.Memberships;

namespace Condo.Modules.Identity.Domain.Assignments;

public sealed class UnitAssignment : Entity
{
    private UnitAssignment() { }

    private UnitAssignment(Guid id, Guid propertyUnitId, Guid userId, BuildingRole role, DateTime createdAtUtc)
    {
        Id = id;
        PropertyUnitId = propertyUnitId;
        UserId = userId;
        Role = role;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid PropertyUnitId { get; private set; }
    public Guid UserId { get; private set; }
    public BuildingRole Role { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static UnitAssignment Create(Guid propertyUnitId, Guid userId, BuildingRole role, DateTime utcNow)
        => new(Guid.NewGuid(), propertyUnitId, userId, role, utcNow);
}
