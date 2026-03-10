using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Contracts.Liabilities;

namespace Condo.Modules.Finance.Application.Liabilities;

public sealed class ListLiabilitiesByBuildingHandler
{
    private readonly ILiabilityRepository _liabilityRepository;

    public ListLiabilitiesByBuildingHandler(ILiabilityRepository liabilityRepository)
    {
        _liabilityRepository = liabilityRepository;
    }

    public async Task<IReadOnlyList<LiabilityDto>> Handle(Guid buildingId, CancellationToken cancellationToken)
    {
        var liabilities = await _liabilityRepository.ListByBuildingIdAsync(buildingId, cancellationToken);
        return liabilities
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new LiabilityDto(
                x.Id,
                x.BuildingId,
                x.ExpenseId,
                x.UnitId,
                x.UserId,
                x.ChargeTarget.ToString(),
                x.UnitNumber,
                x.OriginalAmount,
                x.RemainingAmount,
                x.Status.ToString(),
                x.DueDateUtc,
                x.CreatedAtUtc))
            .ToList();
    }
}
