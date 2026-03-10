namespace Condo.Modules.ExpenseAllocation.Contracts;

public sealed class CreateExpenseRequest
{
    public string Title { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Category { get; set; } = string.Empty;
}
