using Condo.Modules.ExpenseAllocation.Contracts;
using Condo.Modules.Property.Application.Abstractions;

namespace Condo.Modules.ExpenseAllocation.Application.Expenses.PreviewAllocation;

public sealed class PreviewAllocationHandler
{
    private readonly IPropertyUnitRepository _propertyUnitRepository;

    public PreviewAllocationHandler(IPropertyUnitRepository propertyUnitRepository)
    {
        _propertyUnitRepository = propertyUnitRepository;
    }

    public async Task<IReadOnlyList<ExpenseAllocationPreviewItemDto>> Handle(Guid buildingId, decimal amount, CancellationToken cancellationToken)
    {
        var units = await _propertyUnitRepository.ListByBuildingIdAsync(buildingId, cancellationToken);
        var activeUnits = units.Where(x => !x.IsClosed).ToList();

        if (activeUnits.Count == 0)
        {
            return Array.Empty<ExpenseAllocationPreviewItemDto>();
        }

        var totalOwnershipShare = activeUnits.Sum(x => x.OwnershipShare);
        if (totalOwnershipShare <= 0)
        {
            return activeUnits
                .Select(x => new ExpenseAllocationPreviewItemDto(x.Id, x.UnitNumber, x.OwnershipShare, 0m))
                .ToList();
        }

        return activeUnits
            .Select(x => new ExpenseAllocationPreviewItemDto(
                x.Id,
                x.UnitNumber,
                x.OwnershipShare,
                Math.Round(amount * (x.OwnershipShare / totalOwnershipShare), 2, MidpointRounding.AwayFromZero)))
            .ToList();
    }
}
