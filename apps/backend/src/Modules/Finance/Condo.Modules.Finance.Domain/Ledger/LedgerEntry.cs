namespace Condo.Modules.Finance.Domain.Ledger;

public sealed class LedgerEntry
{
    public Guid Id { get; private set; }
    public Guid BuildingId { get; private set; }
    public Guid? UnitId { get; private set; }
    public Guid? LiabilityId { get; private set; }
    public Guid? PaymentId { get; private set; }
    public LedgerEntryType Type { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private LedgerEntry() { }

    private LedgerEntry(Guid id, Guid buildingId, Guid? unitId, Guid? liabilityId, Guid? paymentId,
        LedgerEntryType type, string description, decimal amount, DateTime createdAtUtc)
    {
        Id = id;
        BuildingId = buildingId;
        UnitId = unitId;
        LiabilityId = liabilityId;
        PaymentId = paymentId;
        Type = type;
        Description = description;
        Amount = amount;
        CreatedAtUtc = createdAtUtc;
    }

    public static LedgerEntry Create(Guid buildingId, Guid? unitId, Guid? liabilityId, Guid? paymentId,
        LedgerEntryType type, string description, decimal amount)
        => new(Guid.NewGuid(), buildingId, unitId, liabilityId, paymentId, type, description, amount, DateTime.UtcNow);
}
