using Condo.Modules.ExpenseAllocation.Application.Abstractions;
using Condo.Modules.ExpenseAllocation.Contracts;
using Condo.Modules.ExpenseAllocation.Domain;

namespace Condo.Modules.ExpenseAllocation.Application;

public sealed class FinalizeExpenseAllocationHandler
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IExpenseAllocationRepository _expenseAllocationRepository;
    private readonly PreviewAllocationHandler _previewAllocationHandler;

    public FinalizeExpenseAllocationHandler(
        IExpenseRepository expenseRepository,
        IExpenseAllocationRepository expenseAllocationRepository,
        PreviewAllocationHandler previewAllocationHandler)
    {
        _expenseRepository = expenseRepository;
        _expenseAllocationRepository = expenseAllocationRepository;
        _previewAllocationHandler = previewAllocationHandler;
    }

    public async Task<FinalizeExpenseAllocationResponse?> Handle(Guid buildingId, Guid expenseId, CancellationToken cancellationToken)
    {
        var expense = await _expenseRepository.GetByIdAsync(expenseId, cancellationToken);
        if (expense is null || expense.BuildingId != buildingId)
        {
            return null;
        }

        var existing = await _expenseAllocationRepository.ListByExpenseIdAsync(expenseId, cancellationToken);
        if (existing.Count > 0)
        {
            return new FinalizeExpenseAllocationResponse(expenseId, existing.Count, existing.Sum(x => x.AllocatedAmount));
        }

        var preview = await _previewAllocationHandler.Handle(buildingId, expense.Amount, cancellationToken);
        var allocations = preview
            .Select(x => ExpenseAllocationRecord.Create(expense.Id, x.UnitId, x.UnitNumber, x.OwnershipShare, x.AllocatedAmount))
            .ToList();

        await _expenseAllocationRepository.AddRangeAsync(allocations, cancellationToken);

        return new FinalizeExpenseAllocationResponse(expense.Id, allocations.Count, allocations.Sum(x => x.AllocatedAmount));
    }
}
