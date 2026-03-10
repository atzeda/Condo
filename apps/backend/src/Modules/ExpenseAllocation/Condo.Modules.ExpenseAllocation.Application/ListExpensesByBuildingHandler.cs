using Condo.Modules.ExpenseAllocation.Application.Abstractions;
using Condo.Modules.ExpenseAllocation.Contracts;

namespace Condo.Modules.ExpenseAllocation.Application;

public sealed class ListExpensesByBuildingHandler
{
    private readonly IExpenseRepository _expenseRepository;

    public ListExpensesByBuildingHandler(IExpenseRepository expenseRepository)
    {
        _expenseRepository = expenseRepository;
    }

    public async Task<IReadOnlyList<ExpenseDto>> Handle(Guid buildingId, CancellationToken cancellationToken)
    {
        var expenses = await _expenseRepository.ListByBuildingIdAsync(buildingId, cancellationToken);
        return expenses
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new ExpenseDto(x.Id, x.BuildingId, x.Title, x.Amount, x.Category, x.CreatedAtUtc))
            .ToList();
    }
}
