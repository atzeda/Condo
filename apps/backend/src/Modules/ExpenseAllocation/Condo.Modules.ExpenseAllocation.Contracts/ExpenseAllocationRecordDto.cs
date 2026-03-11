namespace Condo.Modules.ExpenseAllocation.Contracts;

public sealed record ExpenseAllocationRecordDto(
    Guid Id,
    Guid ExpenseId,
    Guid UnitId,
    string UnitNumber,
    decimal OwnershipShareSnapshot,
    decimal AllocatedAmount,
    DateTime CreatedAtUtc);
