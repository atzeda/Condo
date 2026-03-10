namespace Condo.Modules.ExpenseAllocation.Domain;

public sealed class ExpenseAllocationRecord
{
    public Guid Id { get; private set; }
    public Guid ExpenseId { get; private set; }
    public Guid UnitId { get; private set; }
    public string UnitNumber { get; private set; } = string.Empty;
    public decimal OwnershipShareSnapshot { get; private set; }
    public decimal AllocatedAmount { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private ExpenseAllocationRecord() { }

    private ExpenseAllocationRecord(
        Guid id,
        Guid expenseId,
        Guid unitId,
        string unitNumber,
        decimal ownershipShareSnapshot,
        decimal allocatedAmount,
        DateTime createdAtUtc)
    {
        Id = id;
        ExpenseId = expenseId;
        UnitId = unitId;
        UnitNumber = unitNumber;
        OwnershipShareSnapshot = ownershipShareSnapshot;
        AllocatedAmount = allocatedAmount;
        CreatedAtUtc = createdAtUtc;
    }

    public static ExpenseAllocationRecord Create(
        Guid expenseId,
        Guid unitId,
        string unitNumber,
        decimal ownershipShareSnapshot,
        decimal allocatedAmount)
    {
        if (expenseId == Guid.Empty) throw new ArgumentException("Expense id is required.", nameof(expenseId));
        if (unitId == Guid.Empty) throw new ArgumentException("Unit id is required.", nameof(unitId));
        if (string.IsNullOrWhiteSpace(unitNumber)) throw new ArgumentException("Unit number is required.", nameof(unitNumber));
        if (ownershipShareSnapshot < 0) throw new ArgumentException("Ownership share cannot be negative.", nameof(ownershipShareSnapshot));
        if (allocatedAmount < 0) throw new ArgumentException("Allocated amount cannot be negative.", nameof(allocatedAmount));

        return new ExpenseAllocationRecord(
            Guid.NewGuid(),
            expenseId,
            unitId,
            unitNumber.Trim(),
            ownershipShareSnapshot,
            allocatedAmount,
            DateTime.UtcNow);
    }
}