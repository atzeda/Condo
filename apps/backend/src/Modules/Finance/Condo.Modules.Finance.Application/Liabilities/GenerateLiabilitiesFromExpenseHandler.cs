using Condo.Modules.ExpenseAllocation.Application.Abstractions;
using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Contracts.Liabilities;
using Condo.Modules.Finance.Domain.Ledger;
using Condo.Modules.Finance.Domain.Liabilities;
using Condo.Modules.Identity.Application.Abstractions.Repositories;
using Condo.Modules.Identity.Domain.Memberships;

namespace Condo.Modules.Finance.Application.Liabilities;

public sealed class GenerateLiabilitiesFromExpenseHandler
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IExpenseAllocationRepository _expenseAllocationRepository;
    private readonly IUnitAssignmentRepository _unitAssignmentRepository;
    private readonly ILiabilityRepository _liabilityRepository;
    private readonly ILedgerEntryRepository _ledgerEntryRepository;

    public GenerateLiabilitiesFromExpenseHandler(
        IExpenseRepository expenseRepository,
        IExpenseAllocationRepository expenseAllocationRepository,
        IUnitAssignmentRepository unitAssignmentRepository,
        ILiabilityRepository liabilityRepository,
        ILedgerEntryRepository ledgerEntryRepository)
    {
        _expenseRepository = expenseRepository;
        _expenseAllocationRepository = expenseAllocationRepository;
        _unitAssignmentRepository = unitAssignmentRepository;
        _liabilityRepository = liabilityRepository;
        _ledgerEntryRepository = ledgerEntryRepository;
    }

    public async Task<GenerateLiabilitiesResponse?> Handle(Guid buildingId, Guid expenseId, CancellationToken cancellationToken)
    {
        var expense = await _expenseRepository.GetByIdAsync(expenseId, cancellationToken);
        if (expense is null || expense.BuildingId != buildingId)
        {
            return null;
        }

        var existing = await _liabilityRepository.ListByExpenseIdAsync(expenseId, cancellationToken);
        if (existing.Count > 0)
        {
            return new GenerateLiabilitiesResponse(expenseId, existing.Count, existing.Sum(x => x.OriginalAmount), existing.Min(x => x.DueDateUtc));
        }

        var allocations = await _expenseAllocationRepository.ListByExpenseIdAsync(expenseId, cancellationToken);
        if (allocations.Count == 0)
        {
            return null;
        }

        var dueDateUtc = DateTime.UtcNow.Date.AddDays(15);
        var liabilities = new List<Liability>(allocations.Count);
        var ledgerEntries = new List<LedgerEntry>(allocations.Count);

        foreach (var allocation in allocations)
        {
            var assignments = await _unitAssignmentRepository.ListByUnitIdAsync(allocation.UnitId, cancellationToken);
            var tenant = assignments.FirstOrDefault(x => string.Equals(x.Role, BuildingRole.Tenant.ToString(), StringComparison.OrdinalIgnoreCase));
            var owner = assignments.FirstOrDefault(x => string.Equals(x.Role, BuildingRole.Owner.ToString(), StringComparison.OrdinalIgnoreCase));

            Guid? userId = null;
            LiabilityChargeTarget chargeTarget = LiabilityChargeTarget.Unassigned;

            if (tenant is not null)
            {
                userId = tenant.UserId;
                chargeTarget = LiabilityChargeTarget.Tenant;
            }
            else if (owner is not null)
            {
                userId = owner.UserId;
                chargeTarget = LiabilityChargeTarget.Owner;
            }

            var liability = Liability.Create(
                buildingId,
                expense.Id,
                allocation.UnitId,
                userId,
                chargeTarget,
                allocation.UnitNumber,
                allocation.AllocatedAmount,
                dueDateUtc);

            liabilities.Add(liability);
            ledgerEntries.Add(LedgerEntry.Create(
                buildingId,
                allocation.UnitId,
                liability.Id,
                null,
                LedgerEntryType.Charge,
                $"Expense allocation charge for {expense.Title}",
                allocation.AllocatedAmount));
        }

        await _liabilityRepository.AddRangeAsync(liabilities, cancellationToken);
        await _ledgerEntryRepository.AddRangeAsync(ledgerEntries, cancellationToken);

        return new GenerateLiabilitiesResponse(expense.Id, liabilities.Count, liabilities.Sum(x => x.OriginalAmount), dueDateUtc);
    }
}
