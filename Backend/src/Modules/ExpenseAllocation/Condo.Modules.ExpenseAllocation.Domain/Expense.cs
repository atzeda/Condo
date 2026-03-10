namespace Condo.Modules.ExpenseAllocation.Domain;

public sealed class Expense
{
    public Guid Id { get; private set; }
    public Guid BuildingId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public string Category { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    private Expense() { }

    private Expense(Guid id, Guid buildingId, string title, decimal amount, string category, DateTime createdAtUtc)
    {
        Id = id;
        BuildingId = buildingId;
        Title = title;
        Amount = amount;
        Category = category;
        CreatedAtUtc = createdAtUtc;
    }

    public static Expense Create(Guid buildingId, string title, decimal amount, string category)
    {
        if (buildingId == Guid.Empty) throw new ArgumentException("Building id is required.", nameof(buildingId));
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required.", nameof(title));
        if (amount <= 0) throw new ArgumentException("Amount must be greater than zero.", nameof(amount));
        if (string.IsNullOrWhiteSpace(category)) throw new ArgumentException("Category is required.", nameof(category));

        return new Expense(Guid.NewGuid(), buildingId, title.Trim(), amount, category.Trim(), DateTime.UtcNow);
    }
}
