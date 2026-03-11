using Condo.Modules.ExpenseAllocation.Application.Abstractions;
using Condo.Modules.ExpenseAllocation.Contracts;

namespace Condo.Modules.ExpenseAllocation.Application;

public sealed class PreviewAllocationHandler
{
    private readonly IPropertyReadService _propertyReadService;

    public PreviewAllocationHandler(IPropertyReadService propertyReadService)
    {
        _propertyReadService = propertyReadService;
    }

    public async Task<IReadOnlyList<ExpenseAllocationPreviewItemDto>> Handle(Guid buildingId, decimal amount, CancellationToken cancellationToken)
    {
        if (amount <= 0)
        {
            return Array.Empty<ExpenseAllocationPreviewItemDto>();
        }

        var units = await _propertyReadService.ListPropertyUnitsByBuildingIdAsync(buildingId, cancellationToken);
        var activeUnits = units.Where(x => !x.IsClosed).OrderBy(x => x.UnitNumber).ToList();
        if (activeUnits.Count == 0)
        {
            return Array.Empty<ExpenseAllocationPreviewItemDto>();
        }

        var totalShare = activeUnits.Sum(x => x.OwnershipShare);
        if (totalShare <= 0)
        {
            return Array.Empty<ExpenseAllocationPreviewItemDto>();
        }

        var result = new List<ExpenseAllocationPreviewItemDto>(activeUnits.Count);
        decimal allocatedSoFar = 0m;
        for (var i = 0; i < activeUnits.Count; i++)
        {
            var unit = activeUnits[i];
            decimal allocatedAmount;
            if (i == activeUnits.Count - 1)
            {
                allocatedAmount = decimal.Round(amount - allocatedSoFar, 2, MidpointRounding.AwayFromZero);
            }
            else
            {
                allocatedAmount = decimal.Round(amount * (unit.OwnershipShare / totalShare), 2, MidpointRounding.AwayFromZero);
                allocatedSoFar += allocatedAmount;
            }

            result.Add(new ExpenseAllocationPreviewItemDto(unit.Id, unit.UnitNumber, unit.OwnershipShare, allocatedAmount));
        }

        return result;
    }
}
