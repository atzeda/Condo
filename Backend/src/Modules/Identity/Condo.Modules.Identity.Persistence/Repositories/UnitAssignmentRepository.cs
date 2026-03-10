using Condo.Modules.Identity.Application.Abstractions.Repositories;
using Condo.Modules.Identity.Contracts.Assignments;
using Condo.Modules.Identity.Domain.Assignments;
using Condo.Modules.Identity.Domain.Memberships;
using Condo.Modules.Identity.Persistence.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Condo.Modules.Identity.Persistence.Repositories;

public sealed class UnitAssignmentRepository : IUnitAssignmentRepository
{
    private readonly IdentityDbContext _dbContext;

    public UnitAssignmentRepository(IdentityDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(UnitAssignment assignment, CancellationToken cancellationToken = default)
    {
        await _dbContext.UnitAssignments.AddAsync(assignment, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> ExistsByUnitAndRoleAsync(Guid unitId, BuildingRole role, CancellationToken cancellationToken = default)
        => _dbContext.UnitAssignments.AnyAsync(x => x.PropertyUnitId == unitId && x.Role == role, cancellationToken);

    public async Task<IReadOnlyList<UnitAssignmentDto>> ListByUnitIdAsync(Guid unitId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.UnitAssignments
            .AsNoTracking()
            .Where(x => x.PropertyUnitId == unitId)
            .OrderBy(x => x.CreatedAtUtc)
            .Select(x => new UnitAssignmentDto(x.Id, x.PropertyUnitId, x.UserId, x.Role.ToString(), x.CreatedAtUtc))
            .ToListAsync(cancellationToken);
    }
}
