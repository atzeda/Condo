using Condo.Modules.Identity.Application.Abstractions.Repositories;
using Condo.Modules.Identity.Contracts.Memberships;
using Condo.Modules.Identity.Domain.Memberships;
using Condo.Modules.Identity.Persistence.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Condo.Modules.Identity.Persistence.Repositories;

public sealed class BuildingMembershipRepository : IBuildingMembershipRepository
{
    private readonly IdentityDbContext _dbContext;

    public BuildingMembershipRepository(IdentityDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(BuildingMembership membership, CancellationToken cancellationToken = default)
    {
        await _dbContext.BuildingMemberships.AddAsync(membership, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> ExistsAsync(Guid buildingId, Guid userId, BuildingRole role, CancellationToken cancellationToken = default)
        => _dbContext.BuildingMemberships.AnyAsync(x => x.BuildingId == buildingId && x.UserId == userId && x.Role == role, cancellationToken);

    public async Task<IReadOnlyList<BuildingMembershipDto>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.BuildingMemberships
            .AsNoTracking()
            .Where(x => x.BuildingId == buildingId)
            .OrderBy(x => x.CreatedAtUtc)
            .Select(x => new BuildingMembershipDto(x.Id, x.BuildingId, x.UserId, x.Role.ToString(), x.CreatedAtUtc))
            .ToListAsync(cancellationToken);
    }
}
