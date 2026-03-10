using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Contracts.Notices;

namespace Condo.Modules.Finance.Application.Notices;

public sealed class ListPaymentNoticesByBuildingHandler
{
    private readonly ILiabilityRepository _liabilityRepository;

    public ListPaymentNoticesByBuildingHandler(ILiabilityRepository liabilityRepository)
    {
        _liabilityRepository = liabilityRepository;
    }

    public async Task<IReadOnlyList<PaymentNoticeDto>> Handle(Guid buildingId, CancellationToken cancellationToken)
    {
        var liabilities = await _liabilityRepository.ListByBuildingIdAsync(buildingId, cancellationToken);
        return liabilities
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new PaymentNoticeDto(
                x.Id,
                x.BuildingId,
                x.ExpenseId,
                x.UnitId,
                x.UserId,
                x.UnitNumber,
                x.ChargeTarget.ToString(),
                x.OriginalAmount,
                x.RemainingAmount,
                x.Status.ToString(),
                x.DueDateUtc,
                x.CreatedAtUtc))
            .ToList();
    }
}
