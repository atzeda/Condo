using Condo.BuildingBlocks.Application.Common;
using Condo.Modules.Identity.Application.Abstractions.Repositories;
using Condo.Modules.Identity.Domain.Assignments;
using Condo.Modules.Identity.Domain.Memberships;

namespace Condo.Modules.Identity.Application.Assignments.AssignTenantToUnit;

public sealed class AssignTenantToUnitHandler
{
    private readonly IUnitAssignmentRepository _unitAssignmentRepository;

    public AssignTenantToUnitHandler(IUnitAssignmentRepository unitAssignmentRepository)
    {
        _unitAssignmentRepository = unitAssignmentRepository;
    }

    public async Task<Result<Guid>> Handle(Guid unitId, Guid userId, CancellationToken cancellationToken)
    {
        var exists = await _unitAssignmentRepository.ExistsByUnitAndRoleAsync(unitId, BuildingRole.Tenant, cancellationToken);
        if (exists)
        {
            return Result<Guid>.Failure("A tenant is already assigned to this unit.");
        }

        var assignment = UnitAssignment.Create(unitId, userId, BuildingRole.Tenant, DateTime.UtcNow);
        await _unitAssignmentRepository.AddAsync(assignment, cancellationToken);
        return Result<Guid>.Success(assignment.Id);
    }
}
