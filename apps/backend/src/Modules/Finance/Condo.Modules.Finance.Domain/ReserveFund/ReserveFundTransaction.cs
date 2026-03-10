namespace Condo.Modules.Finance.Domain.ReserveFund;

public sealed class ReserveFundTransaction
{
    public Guid Id { get; private set; }
    public Guid BuildingId { get; private set; }
    public ReserveFundTransactionType Type { get; private set; }
    public decimal Amount { get; private set; }
    public string Note { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    private ReserveFundTransaction() { }

    private ReserveFundTransaction(Guid id, Guid buildingId, ReserveFundTransactionType type, decimal amount, string note, DateTime createdAtUtc)
    {
        Id = id;
        BuildingId = buildingId;
        Type = type;
        Amount = amount;
        Note = note;
        CreatedAtUtc = createdAtUtc;
    }

    public static ReserveFundTransaction CreateDeposit(Guid buildingId, decimal amount, string? note)
    {
        if (buildingId == Guid.Empty) throw new ArgumentException("Building id is required.", nameof(buildingId));
        if (amount <= 0) throw new ArgumentException("Amount must be greater than zero.", nameof(amount));
        return new ReserveFundTransaction(Guid.NewGuid(), buildingId, ReserveFundTransactionType.Deposit, amount, note?.Trim() ?? string.Empty, DateTime.UtcNow);
    }

    public static ReserveFundTransaction CreateWithdrawal(Guid buildingId, decimal amount, string? note)
    {
        if (buildingId == Guid.Empty) throw new ArgumentException("Building id is required.", nameof(buildingId));
        if (amount <= 0) throw new ArgumentException("Amount must be greater than zero.", nameof(amount));
        return new ReserveFundTransaction(Guid.NewGuid(), buildingId, ReserveFundTransactionType.Withdrawal, amount, note?.Trim() ?? string.Empty, DateTime.UtcNow);
    }
}
