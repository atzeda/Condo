namespace Condo.Modules.Finance.Domain.Liabilities;

public sealed class Liability
{
    public Guid Id { get; private set; }
    public Guid BuildingId { get; private set; }
    public Guid ExpenseId { get; private set; }
    public Guid UnitId { get; private set; }
    public Guid? UserId { get; private set; }
    public LiabilityChargeTarget ChargeTarget { get; private set; }
    public string UnitNumber { get; private set; } = string.Empty;
    public decimal OriginalAmount { get; private set; }
    public decimal RemainingAmount { get; private set; }
    public LiabilityStatus Status { get; private set; }
    public DateTime DueDateUtc { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private Liability() { }

    private Liability(
        Guid id,
        Guid buildingId,
        Guid expenseId,
        Guid unitId,
        Guid? userId,
        LiabilityChargeTarget chargeTarget,
        string unitNumber,
        decimal originalAmount,
        decimal remainingAmount,
        LiabilityStatus status,
        DateTime dueDateUtc,
        DateTime createdAtUtc)
    {
        Id = id;
        BuildingId = buildingId;
        ExpenseId = expenseId;
        UnitId = unitId;
        UserId = userId;
        ChargeTarget = chargeTarget;
        UnitNumber = unitNumber;
        OriginalAmount = originalAmount;
        RemainingAmount = remainingAmount;
        Status = status;
        DueDateUtc = dueDateUtc;
        CreatedAtUtc = createdAtUtc;
    }

    public static Liability Create(
        Guid buildingId,
        Guid expenseId,
        Guid unitId,
        Guid? userId,
        LiabilityChargeTarget chargeTarget,
        string unitNumber,
        decimal amount,
        DateTime dueDateUtc)
    {
        if (buildingId == Guid.Empty) throw new ArgumentException("Building id is required.", nameof(buildingId));
        if (expenseId == Guid.Empty) throw new ArgumentException("Expense id is required.", nameof(expenseId));
        if (unitId == Guid.Empty) throw new ArgumentException("Unit id is required.", nameof(unitId));
        if (string.IsNullOrWhiteSpace(unitNumber)) throw new ArgumentException("Unit number is required.", nameof(unitNumber));
        if (amount <= 0) throw new ArgumentException("Amount must be greater than zero.", nameof(amount));

        return new Liability(
            Guid.NewGuid(),
            buildingId,
            expenseId,
            unitId,
            userId,
            chargeTarget,
            unitNumber.Trim(),
            amount,
            amount,
            LiabilityStatus.Open,
            dueDateUtc,
            DateTime.UtcNow);
    }

    public decimal ApplyPayment(decimal amount)
    {
        if (amount <= 0) return 0m;
        if (Status == LiabilityStatus.Paid || RemainingAmount <= 0) return 0m;

        var applied = Math.Min(amount, RemainingAmount);
        RemainingAmount = decimal.Round(RemainingAmount - applied, 2, MidpointRounding.AwayFromZero);

        if (RemainingAmount <= 0m)
        {
            Status = LiabilityStatus.Paid;
        }
        else if (RemainingAmount < OriginalAmount)
        {
            Status = LiabilityStatus.PartiallyPaid;
        }
        else
        {
            Status = LiabilityStatus.Open;
        }

        return applied;
    }
}