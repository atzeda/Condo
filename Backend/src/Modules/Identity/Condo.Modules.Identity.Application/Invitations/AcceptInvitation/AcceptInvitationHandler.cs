using Condo.BuildingBlocks.Application.Abstractions;
using Condo.BuildingBlocks.Application.Common;
using Condo.Modules.Identity.Application.Abstractions.Repositories;
using Condo.Modules.Identity.Domain.Assignments;
using Condo.Modules.Identity.Domain.Invitations;
using Condo.Modules.Identity.Domain.Memberships;

namespace Condo.Modules.Identity.Application.Invitations.AcceptInvitation;

public sealed class AcceptInvitationHandler
{
    private readonly IInvitationRepository _invitationRepository;
    private readonly IBuildingMembershipRepository _buildingMembershipRepository;
    private readonly IUnitAssignmentRepository _unitAssignmentRepository;
    private readonly ICurrentUser _currentUser;

    public AcceptInvitationHandler(
        IInvitationRepository invitationRepository,
        IBuildingMembershipRepository buildingMembershipRepository,
        IUnitAssignmentRepository unitAssignmentRepository,
        ICurrentUser currentUser)
    {
        _invitationRepository = invitationRepository;
        _buildingMembershipRepository = buildingMembershipRepository;
        _unitAssignmentRepository = unitAssignmentRepository;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(string code, CancellationToken cancellationToken)
    {
        var invitation = await _invitationRepository.GetByCodeAsync(code, cancellationToken);
        if (invitation is null)
        {
            return Result.Failure("Invitation was not found.");
        }

        if (invitation.Status != InvitationStatus.Pending)
        {
            return Result.Failure("Invitation is no longer pending.");
        }

        if (invitation.IsExpired(DateTime.UtcNow))
        {
            invitation.MarkExpired();
            await _invitationRepository.UpdateAsync(invitation, cancellationToken);
            return Result.Failure("Invitation has expired.");
        }

        var userId = _currentUser.UserId ?? Guid.NewGuid();

        var membershipExists = await _buildingMembershipRepository.ExistsAsync(invitation.BuildingId, userId, invitation.Role, cancellationToken);
        if (!membershipExists)
        {
            var membership = BuildingMembership.Create(invitation.BuildingId, userId, invitation.Role, DateTime.UtcNow);
            await _buildingMembershipRepository.AddAsync(membership, cancellationToken);
        }

        var assignmentExists = await _unitAssignmentRepository.ExistsByUnitAndRoleAsync(invitation.PropertyUnitId, invitation.Role, cancellationToken);
        if (!assignmentExists)
        {
            var assignment = UnitAssignment.Create(invitation.PropertyUnitId, userId, invitation.Role, DateTime.UtcNow);
            await _unitAssignmentRepository.AddAsync(assignment, cancellationToken);
        }

        invitation.Accept(DateTime.UtcNow);
        await _invitationRepository.UpdateAsync(invitation, cancellationToken);

        return Result.Success();
    }
}
