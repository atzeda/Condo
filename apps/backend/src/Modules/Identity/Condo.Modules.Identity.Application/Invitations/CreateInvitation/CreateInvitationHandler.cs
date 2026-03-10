using Condo.BuildingBlocks.Application.Common;
using Condo.Modules.Identity.Application.Abstractions.Repositories;
using Condo.Modules.Identity.Domain.Invitations;
using Condo.Modules.Identity.Domain.Memberships;

namespace Condo.Modules.Identity.Application.Invitations.CreateInvitation;

public sealed class CreateInvitationHandler
{
    private readonly IInvitationRepository _invitationRepository;

    public CreateInvitationHandler(IInvitationRepository invitationRepository)
    {
        _invitationRepository = invitationRepository;
    }

    public async Task<Result<string>> Handle(CreateInvitationCommand command, CancellationToken cancellationToken)
    {
        var exists = await _invitationRepository.ExistsPendingByBuildingUnitAndRoleAsync(
            command.BuildingId,
            command.PropertyUnitId,
            command.Role,
            cancellationToken);

        if (exists)
        {
            return Result<string>.Failure("A pending invitation already exists for this unit and role.");
        }

        var role = Enum.Parse<BuildingRole>(command.Role, ignoreCase: true);
        var invitation = Invitation.Create(command.BuildingId, command.PropertyUnitId, command.Email, role, DateTime.UtcNow);

        await _invitationRepository.AddAsync(invitation, cancellationToken);

        return Result<string>.Success(invitation.Code);
    }
}
