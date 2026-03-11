namespace Condo.Modules.Orchestration.Application.Abstractions;

public interface ILedgerWorkflowGateway
{
    Task<GenerateLiabilitiesSnapshot?> GenerateLiabilitiesAsync(Guid buildingId, Guid expenseId, CancellationToken cancellationToken = default);
}

public sealed record GenerateLiabilitiesSnapshot(
    Guid ExpenseId,
    int LiabilityCount,
    decimal TotalAmount,
    DateTime DueDateUtc);
