using Condo.Modules.Identity.Application.Abstractions.Repositories;
using Condo.Modules.Identity.Contracts.Invitations;
using Condo.Modules.Identity.Domain.Invitations;
using Condo.Modules.Identity.Persistence.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Condo.Modules.Identity.Persistence.Repositories;

public sealed class InvitationRepository : IInvitationRepository
{
    private readonly IdentityDbContext _dbContext;

    public InvitationRepository(IdentityDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Invitation invitation, CancellationToken cancellationToken = default)
    {
        await _dbContext.Invitations.AddAsync(invitation, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<Invitation?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
        => _dbContext.Invitations.FirstOrDefaultAsync(x => x.Code == code, cancellationToken);

    public async Task<IReadOnlyList<InvitationDto>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Invitations
            .AsNoTracking()
            .Where(x => x.BuildingId == buildingId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new InvitationDto(
                x.Id,
                x.BuildingId,
                x.PropertyUnitId,
                x.Email,
                x.Role.ToString(),
                x.Code,
                x.Status.ToString(),
                x.CreatedAtUtc,
                x.ExpiresAtUtc,
                x.AcceptedAtUtc))
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsPendingByBuildingUnitAndRoleAsync(Guid buildingId, Guid propertyUnitId, string role, CancellationToken cancellationToken = default)
        => _dbContext.Invitations.AnyAsync(x => x.BuildingId == buildingId && x.PropertyUnitId == propertyUnitId && x.Status == InvitationStatus.Pending && x.Role.ToString() == role, cancellationToken);

    public async Task UpdateAsync(Invitation invitation, CancellationToken cancellationToken = default)
    {
        _dbContext.Invitations.Update(invitation);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
