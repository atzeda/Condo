using Condo.BuildingBlocks.Domain.Abstractions;

namespace Condo.Modules.Identity.Domain.Memberships;

public sealed class BuildingMembership : Entity
{
    private BuildingMembership() { }

    private BuildingMembership(Guid id, Guid buildingId, Guid userId, BuildingRole role, DateTime createdAtUtc)
    {
        Id = id;
        BuildingId = buildingId;
        UserId = userId;
        Role = role;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid BuildingId { get; private set; }
    public Guid UserId { get; private set; }
    public BuildingRole Role { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static BuildingMembership Create(Guid buildingId, Guid userId, BuildingRole role, DateTime utcNow)
        => new(Guid.NewGuid(), buildingId, userId, role, utcNow);
}
