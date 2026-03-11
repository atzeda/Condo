namespace Condo.Modules.Finance.Application.Abstractions;

public interface IUnitAssignmentReadService
{
    Task<IReadOnlyList<UnitAssignmentSnapshot>> ListByUnitIdAsync(Guid unitId, CancellationToken cancellationToken = default);
}

public sealed record UnitAssignmentSnapshot(
    Guid UserId,
    UnitAssignmentRole Role);

public enum UnitAssignmentRole
{
    Unknown = 0,
    Owner = 1,
    Tenant = 2
}
