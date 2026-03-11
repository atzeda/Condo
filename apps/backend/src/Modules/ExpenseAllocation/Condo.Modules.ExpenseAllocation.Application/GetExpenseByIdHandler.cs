using Condo.Modules.ExpenseAllocation.Application.Abstractions;
using Condo.Modules.ExpenseAllocation.Contracts;

namespace Condo.Modules.ExpenseAllocation.Application;

public sealed class GetExpenseByIdHandler
{
    private readonly IExpenseRepository _expenseRepository;

    public GetExpenseByIdHandler(IExpenseRepository expenseRepository)
    {
        _expenseRepository = expenseRepository;
    }

    public async Task<ExpenseDto?> Handle(Guid expenseId, CancellationToken cancellationToken)
    {
        var expense = await _expenseRepository.GetByIdAsync(expenseId, cancellationToken);
        return expense is null
            ? null
            : new ExpenseDto(expense.Id, expense.BuildingId, expense.Title, expense.Amount, expense.Category, expense.CreatedAtUtc);
    }
}
