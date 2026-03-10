using Condo.Modules.Property.Application.Abstractions;
using Condo.Modules.Property.Contracts.PropertyUnits;
using Condo.Modules.Property.Domain.PropertyUnits;
using Condo.Modules.Property.Persistence.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Condo.Modules.Property.Persistence.Repositories;

public sealed class PropertyUnitRepository : IPropertyUnitRepository
{
    private readonly PropertyDbContext _dbContext;

    public PropertyUnitRepository(PropertyDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(PropertyUnit propertyUnit, CancellationToken cancellationToken)
    {
        await _dbContext.PropertyUnits.AddAsync(propertyUnit, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<PropertyUnit?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _dbContext.PropertyUnits
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<bool> ExistsByBuildingAndUnitNumberAsync(Guid buildingId, string unitNumber, CancellationToken cancellationToken)
    {
        var normalizedUnitNumber = unitNumber.Trim();

        return _dbContext.PropertyUnits
            .AnyAsync(x => x.BuildingId == buildingId && x.UnitNumber == normalizedUnitNumber, cancellationToken);
    }

    public Task<bool> ExistsOtherByBuildingAndUnitNumberAsync(Guid buildingId, Guid excludedId, string unitNumber, CancellationToken cancellationToken)
    {
        var normalizedUnitNumber = unitNumber.Trim();

        return _dbContext.PropertyUnits
            .AnyAsync(x => x.BuildingId == buildingId && x.Id != excludedId && x.UnitNumber == normalizedUnitNumber, cancellationToken);
    }

    public async Task<IReadOnlyList<PropertyUnitDto>> ListByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken)
    {
        return await _dbContext.PropertyUnits
            .AsNoTracking()
            .Where(x => x.BuildingId == buildingId)
            .OrderBy(x => x.UnitNumber)
            .Select(x => new PropertyUnitDto(
                x.Id,
                x.BuildingId,
                x.UnitNumber,
                x.Type.ToString(),
                x.OwnershipShare,
                x.IsClosed))
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateAsync(PropertyUnit propertyUnit, CancellationToken cancellationToken)
    {
        _dbContext.PropertyUnits.Update(propertyUnit);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
