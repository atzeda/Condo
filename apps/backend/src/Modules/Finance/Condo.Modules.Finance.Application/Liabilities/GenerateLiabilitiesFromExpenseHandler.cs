using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Contracts.Liabilities;
using Condo.Modules.Finance.Domain.Ledger;
using Condo.Modules.Finance.Domain.Liabilities;

namespace Condo.Modules.Finance.Application.Liabilities;

public sealed class GenerateLiabilitiesFromExpenseHandler
{
    private readonly IExpenseAllocationReadService _expenseAllocationReadService;
    private readonly IUnitAssignmentReadService _unitAssignmentReadService;
    private readonly ILiabilityRepository _liabilityRepository;
    private readonly ILedgerEntryRepository _ledgerEntryRepository;

    public GenerateLiabilitiesFromExpenseHandler(
        IExpenseAllocationReadService expenseAllocationReadService,
        IUnitAssignmentReadService unitAssignmentReadService,
        ILiabilityRepository liabilityRepository,
        ILedgerEntryRepository ledgerEntryRepository)
    {
        _expenseAllocationReadService = expenseAllocationReadService;
        _unitAssignmentReadService = unitAssignmentReadService;
        _liabilityRepository = liabilityRepository;
        _ledgerEntryRepository = ledgerEntryRepository;
    }

    public async Task<GenerateLiabilitiesResponse?> Handle(Guid buildingId, Guid expenseId, CancellationToken cancellationToken)
    {
        var expense = await _expenseAllocationReadService.GetExpenseByIdAsync(expenseId, cancellationToken);
        if (expense is null || expense.BuildingId != buildingId)
        {
            return null;
        }

        var existing = await _liabilityRepository.ListByExpenseIdAsync(expenseId, cancellationToken);
        if (existing.Count > 0)
        {
            return new GenerateLiabilitiesResponse(expenseId, existing.Count, existing.Sum(x => x.OriginalAmount), existing.Min(x => x.DueDateUtc));
        }

        var allocations = await _expenseAllocationReadService.ListAllocationsByExpenseIdAsync(expenseId, cancellationToken);
        if (allocations.Count == 0)
        {
            return null;
        }

        var dueDateUtc = DateTime.UtcNow.Date.AddDays(15);
        var liabilities = new List<Liability>(allocations.Count);
        var ledgerEntries = new List<LedgerEntry>(allocations.Count);

        foreach (var allocation in allocations)
        {
            var assignments = await _unitAssignmentReadService.ListByUnitIdAsync(allocation.UnitId, cancellationToken);
            var tenant = assignments.FirstOrDefault(x => x.Role == UnitAssignmentRole.Tenant);
            var owner = assignments.FirstOrDefault(x => x.Role == UnitAssignmentRole.Owner);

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
