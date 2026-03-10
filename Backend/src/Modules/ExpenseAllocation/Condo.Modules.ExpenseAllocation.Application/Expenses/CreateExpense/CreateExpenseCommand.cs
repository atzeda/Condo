namespace Condo.Modules.ExpenseAllocation.Application.Expenses.CreateExpense;

public sealed record CreateExpenseCommand(
    Guid BuildingId,
    string Title,
    decimal Amount,
    string Category
);
