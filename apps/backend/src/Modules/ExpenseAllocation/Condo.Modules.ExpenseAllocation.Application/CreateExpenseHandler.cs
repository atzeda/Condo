using Condo.Modules.ExpenseAllocation.Application.Abstractions;
using Condo.Modules.ExpenseAllocation.Contracts;
using Condo.Modules.ExpenseAllocation.Domain;

namespace Condo.Modules.ExpenseAllocation.Application;

public sealed class CreateExpenseHandler
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IPropertyReadService _propertyReadService;

    public CreateExpenseHandler(
        IExpenseRepository expenseRepository,
        IPropertyReadService propertyReadService)
    {
        _expenseRepository = expenseRepository;
        _propertyReadService = propertyReadService;
    }

    public async Task<ExpenseDto> Handle(Guid buildingId, string title, decimal amount, string category, CancellationToken cancellationToken)
    {
        var buildingExists = await _propertyReadService.BuildingExistsAsync(buildingId, cancellationToken);
        if (!buildingExists)
        {
            throw new InvalidOperationException($"Building '{buildingId}' was not found.");
        }

        var expense = Expense.Create(buildingId, title, amount, category);
        await _expenseRepository.AddAsync(expense, cancellationToken);
        return new ExpenseDto(expense.Id, expense.BuildingId, expense.Title, expense.Amount, expense.Category, expense.CreatedAtUtc);
    }
}
