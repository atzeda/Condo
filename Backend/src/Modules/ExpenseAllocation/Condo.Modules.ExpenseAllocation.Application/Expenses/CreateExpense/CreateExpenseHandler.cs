using Condo.BuildingBlocks.Application.Common;
using Condo.Modules.ExpenseAllocation.Application.Abstractions.Repositories;
using Condo.Modules.ExpenseAllocation.Domain;
using Condo.Modules.Property.Application.Abstractions.Repositories;

namespace Condo.Modules.ExpenseAllocation.Application.Expenses.CreateExpense;

public sealed class CreateExpenseHandler
{
    private readonly IBuildingRepository _buildingRepository;
    private readonly IExpenseRepository _expenseRepository;

    public CreateExpenseHandler(IBuildingRepository buildingRepository, IExpenseRepository expenseRepository)
    {
        _buildingRepository = buildingRepository;
        _expenseRepository = expenseRepository;
    }

    public async Task<Result<Guid>> Handle(CreateExpenseCommand command, CancellationToken cancellationToken)
    {
        var building = await _buildingRepository.GetByIdAsync(command.BuildingId, cancellationToken);
        if (building is null)
        {
            return Result<Guid>.Failure("Building was not found.");
        }

        var expense = Expense.Create(command.BuildingId, command.Title, command.Amount, command.Category);
        await _expenseRepository.AddAsync(expense, cancellationToken);

        return Result<Guid>.Success(expense.Id);
    }
}
