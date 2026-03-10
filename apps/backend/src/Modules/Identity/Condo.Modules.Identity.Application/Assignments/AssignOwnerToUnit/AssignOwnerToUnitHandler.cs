using Condo.BuildingBlocks.Application.Common;
using Condo.Modules.Identity.Application.Abstractions.Repositories;
using Condo.Modules.Identity.Domain.Assignments;
using Condo.Modules.Identity.Domain.Memberships;

namespace Condo.Modules.Identity.Application.Assignments.AssignOwnerToUnit;

public sealed class AssignOwnerToUnitHandler
{
    private readonly IUnitAssignmentRepository _unitAssignmentRepository;
    private readonly IBuildingMembershipRepository _buildingMembershipRepository;

    public AssignOwnerToUnitHandler(
        IUnitAssignmentRepository unitAssignmentRepository,
        IBuildingMembershipRepository buildingMembershipRepository)
    {
        _unitAssignmentRepository = unitAssignmentRepository;
        _buildingMembershipRepository = buildingMembershipRepository;
    }

    public async Task<Result<Guid>> Handle(Guid unitId, Guid userId, CancellationToken cancellationToken)
    {
        var exists = await _unitAssignmentRepository.ExistsByUnitAndRoleAsync(unitId, BuildingRole.Owner, cancellationToken);
        if (exists)
        {
            return Result<Guid>.Failure("An owner is already assigned to this unit.");
        }

        var assignment = UnitAssignment.Create(unitId, userId, BuildingRole.Owner, DateTime.UtcNow);
        await _unitAssignmentRepository.AddAsync(assignment, cancellationToken);
        return Result<Guid>.Success(assignment.Id);
    }
}
