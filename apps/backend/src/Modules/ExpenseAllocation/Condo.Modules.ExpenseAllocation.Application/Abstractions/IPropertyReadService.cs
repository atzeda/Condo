namespace Condo.Modules.ExpenseAllocation.Application.Abstractions;

public interface IPropertyReadService
{
    Task<bool> BuildingExistsAsync(Guid buildingId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PropertyUnitAllocationSnapshot>> ListPropertyUnitsByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default);
}

public sealed record PropertyUnitAllocationSnapshot(
    Guid Id,
    string UnitNumber,
    decimal OwnershipShare,
    bool IsClosed);
