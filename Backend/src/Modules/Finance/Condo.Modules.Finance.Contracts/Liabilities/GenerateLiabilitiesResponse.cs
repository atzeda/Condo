namespace Condo.Modules.Finance.Contracts.Liabilities;

public sealed record GenerateLiabilitiesResponse(
    Guid ExpenseId,
    int LiabilitiesCount,
    decimal TotalAmount,
    DateTime DueDateUtc
);
