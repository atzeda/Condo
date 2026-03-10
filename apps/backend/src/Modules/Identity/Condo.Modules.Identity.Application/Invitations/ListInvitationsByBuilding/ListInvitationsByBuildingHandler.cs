using Condo.Modules.Identity.Application.Abstractions.Repositories;
using Condo.Modules.Identity.Contracts.Invitations;

namespace Condo.Modules.Identity.Application.Invitations.ListInvitationsByBuilding;

public sealed class ListInvitationsByBuildingHandler
{
    private readonly IInvitationRepository _invitationRepository;

    public ListInvitationsByBuildingHandler(IInvitationRepository invitationRepository)
    {
        _invitationRepository = invitationRepository;
    }

    public Task<IReadOnlyList<InvitationDto>> Handle(Guid buildingId, CancellationToken cancellationToken)
        => _invitationRepository.ListByBuildingIdAsync(buildingId, cancellationToken);
}
