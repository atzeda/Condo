using Condo.Modules.ExpenseAllocation.Application.Abstractions;
using Condo.Modules.ExpenseAllocation.Contracts;

namespace Condo.Modules.ExpenseAllocation.Application;

public sealed class ListExpenseAllocationsByExpenseHandler
{
    private readonly IExpenseAllocationRepository _expenseAllocationRepository;

    public ListExpenseAllocationsByExpenseHandler(IExpenseAllocationRepository expenseAllocationRepository)
    {
        _expenseAllocationRepository = expenseAllocationRepository;
    }

    public async Task<IReadOnlyList<ExpenseAllocationRecordDto>> Handle(Guid expenseId, CancellationToken cancellationToken)
    {
        var allocations = await _expenseAllocationRepository.ListByExpenseIdAsync(expenseId, cancellationToken);
        return allocations
            .OrderBy(x => x.UnitNumber)
            .Select(x => new ExpenseAllocationRecordDto(
                x.Id,
                x.ExpenseId,
                x.UnitId,
                x.UnitNumber,
                x.OwnershipShareSnapshot,
                x.AllocatedAmount,
                x.CreatedAtUtc))
            .ToList();
    }
}
