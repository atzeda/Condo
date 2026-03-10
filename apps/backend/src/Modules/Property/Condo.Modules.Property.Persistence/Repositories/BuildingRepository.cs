using Condo.Modules.Property.Application.Abstractions.Repositories;
using Condo.Modules.Property.Contracts.Buildings;
using Condo.Modules.Property.Domain.Buildings;
using Condo.Modules.Property.Persistence.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Condo.Modules.Property.Persistence.Repositories;

public sealed class BuildingRepository : IBuildingRepository
{
    private readonly PropertyDbContext _dbContext;

    public BuildingRepository(PropertyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Building building, CancellationToken cancellationToken = default)
    {
        await _dbContext.Buildings.AddAsync(building, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<Building?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Buildings
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<BuildingDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Buildings
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new BuildingDto(
                x.Id,
                x.Name,
                x.BuildingCode,
                x.AddressLine,
                x.SetupState.ToString()))
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsByBuildingCodeAsync(string buildingCode, CancellationToken cancellationToken = default)
    {
        var normalizedCode = buildingCode.Trim().ToUpperInvariant();

        return _dbContext.Buildings
            .AnyAsync(x => x.BuildingCode == normalizedCode, cancellationToken);
    }

    public Task<bool> ExistsOtherByBuildingCodeAsync(Guid excludedId, string buildingCode, CancellationToken cancellationToken = default)
    {
        var normalizedCode = buildingCode.Trim().ToUpperInvariant();

        return _dbContext.Buildings
            .AnyAsync(x => x.Id != excludedId && x.BuildingCode == normalizedCode, cancellationToken);
    }

    public async Task UpdateAsync(Building building, CancellationToken cancellationToken = default)
    {
        _dbContext.Buildings.Update(building);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
