using Condo.Modules.Identity.Contracts.Assignments;
using Condo.Modules.Identity.Domain.Assignments;
using Condo.Modules.Identity.Domain.Memberships;

namespace Condo.Modules.Identity.Application.Abstractions.Repositories;

public interface IUnitAssignmentRepository
{
    Task AddAsync(UnitAssignment assignment, CancellationToken cancellationToken = default);
    Task<bool> ExistsByUnitAndRoleAsync(Guid unitId, BuildingRole role, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UnitAssignmentDto>> ListByUnitIdAsync(Guid unitId, CancellationToken cancellationToken = default);
}
