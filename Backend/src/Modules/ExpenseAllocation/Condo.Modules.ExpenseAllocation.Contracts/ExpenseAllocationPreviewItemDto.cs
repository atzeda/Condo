namespace Condo.Modules.ExpenseAllocation.Contracts;

public sealed record ExpenseAllocationPreviewItemDto(
    Guid UnitId,
    string UnitNumber,
    decimal OwnershipShare,
    decimal AllocatedAmount
);
