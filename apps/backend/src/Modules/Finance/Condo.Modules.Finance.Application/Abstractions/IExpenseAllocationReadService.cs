namespace Condo.Modules.Finance.Application.Abstractions;

public interface IExpenseAllocationReadService
{
    Task<ExpenseSnapshot?> GetExpenseByIdAsync(Guid expenseId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExpenseAllocationSnapshot>> ListAllocationsByExpenseIdAsync(Guid expenseId, CancellationToken cancellationToken = default);
}

public sealed record ExpenseSnapshot(
    Guid Id,
    Guid BuildingId,
    string Title,
    decimal Amount,
    string Category,
    DateTime CreatedAtUtc);

public sealed record ExpenseAllocationSnapshot(
    Guid UnitId,
    string UnitNumber,
    decimal AllocatedAmount);
