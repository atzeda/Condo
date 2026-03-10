using Condo.BuildingBlocks.Domain.Abstractions;
using Condo.Modules.Identity.Domain.Memberships;

namespace Condo.Modules.Identity.Domain.Invitations;

public sealed class Invitation : Entity
{
    private Invitation() { }

    private Invitation(Guid id, Guid buildingId, Guid propertyUnitId, string email, BuildingRole role, string code, DateTime createdAtUtc, DateTime expiresAtUtc)
    {
        Id = id;
        BuildingId = buildingId;
        PropertyUnitId = propertyUnitId;
        Email = email;
        Role = role;
        Code = code;
        CreatedAtUtc = createdAtUtc;
        ExpiresAtUtc = expiresAtUtc;
        Status = InvitationStatus.Pending;
    }

    public Guid BuildingId { get; private set; }
    public Guid PropertyUnitId { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public BuildingRole Role { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public InvitationStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }
    public DateTime? AcceptedAtUtc { get; private set; }

    public static Invitation Create(Guid buildingId, Guid propertyUnitId, string email, BuildingRole role, DateTime utcNow)
    {
        var code = Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();
        return new Invitation(Guid.NewGuid(), buildingId, propertyUnitId, email.Trim(), role, code, utcNow, utcNow.AddDays(7));
    }

    public bool IsExpired(DateTime utcNow) => Status == InvitationStatus.Pending && utcNow > ExpiresAtUtc;

    public void Accept(DateTime utcNow)
    {
        Status = InvitationStatus.Accepted;
        AcceptedAtUtc = utcNow;
    }

    public void Revoke()
    {
        Status = InvitationStatus.Revoked;
    }

    public void MarkExpired()
    {
        Status = InvitationStatus.Expired;
    }
}
