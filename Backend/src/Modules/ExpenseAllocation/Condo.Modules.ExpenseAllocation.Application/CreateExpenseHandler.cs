using Condo.Modules.ExpenseAllocation.Application.Abstractions;
using Condo.Modules.ExpenseAllocation.Contracts;
using Condo.Modules.ExpenseAllocation.Domain;

namespace Condo.Modules.ExpenseAllocation.Application;

public sealed class CreateExpenseHandler
{
    private readonly IExpenseRepository _expenseRepository;

    public CreateExpenseHandler(IExpenseRepository expenseRepository)
    {
        _expenseRepository = expenseRepository;
    }

    public async Task<ExpenseDto> Handle(Guid buildingId, string title, decimal amount, string category, CancellationToken cancellationToken)
    {
        var expense = Expense.Create(buildingId, title, amount, category);
        await _expenseRepository.AddAsync(expense, cancellationToken);
        return new ExpenseDto(expense.Id, expense.BuildingId, expense.Title, expense.Amount, expense.Category, expense.CreatedAtUtc);
    }
}
