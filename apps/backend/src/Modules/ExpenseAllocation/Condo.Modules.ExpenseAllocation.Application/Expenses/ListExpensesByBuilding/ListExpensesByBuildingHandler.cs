using Condo.Modules.ExpenseAllocation.Application.Abstractions.Repositories;
using Condo.Modules.ExpenseAllocation.Contracts;

namespace Condo.Modules.ExpenseAllocation.Application.Expenses.ListExpensesByBuilding;

public sealed class ListExpensesByBuildingHandler
{
    private readonly IExpenseRepository _expenseRepository;

    public ListExpensesByBuildingHandler(IExpenseRepository expenseRepository)
    {
        _expenseRepository = expenseRepository;
    }

    public Task<IReadOnlyList<ExpenseDto>> Handle(Guid buildingId, CancellationToken cancellationToken)
    {
        return _expenseRepository.ListByBuildingIdAsync(buildingId, cancellationToken);
    }
}
