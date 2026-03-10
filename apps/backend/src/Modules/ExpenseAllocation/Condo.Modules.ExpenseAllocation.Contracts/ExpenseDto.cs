namespace Condo.Modules.ExpenseAllocation.Contracts;

public sealed record ExpenseDto(
    Guid Id,
    Guid BuildingId,
    string Title,
    decimal Amount,
    string Category,
    DateTime CreatedAtUtc
);
