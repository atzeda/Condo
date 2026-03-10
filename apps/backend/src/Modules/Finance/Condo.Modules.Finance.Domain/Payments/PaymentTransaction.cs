namespace Condo.Modules.Finance.Domain.Payments;

public sealed class PaymentTransaction
{
    public Guid Id { get; private set; }
    public Guid BuildingId { get; private set; }
    public Guid UnitId { get; private set; }
    public decimal Amount { get; private set; }
    public string Note { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    private PaymentTransaction() { }

    private PaymentTransaction(Guid id, Guid buildingId, Guid unitId, decimal amount, string note, DateTime createdAtUtc)
    {
        Id = id;
        BuildingId = buildingId;
        UnitId = unitId;
        Amount = amount;
        Note = note;
        CreatedAtUtc = createdAtUtc;
    }

    public static PaymentTransaction Create(Guid buildingId, Guid unitId, decimal amount, string? note)
    {
        if (buildingId == Guid.Empty) throw new ArgumentException("Building id is required.", nameof(buildingId));
        if (unitId == Guid.Empty) throw new ArgumentException("Unit id is required.", nameof(unitId));
        if (amount <= 0) throw new ArgumentException("Amount must be greater than zero.", nameof(amount));

        return new PaymentTransaction(Guid.NewGuid(), buildingId, unitId, amount, note?.Trim() ?? string.Empty, DateTime.UtcNow);
    }
}
