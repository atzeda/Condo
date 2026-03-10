namespace Condo.Modules.Identity.Contracts.Assignments;

public sealed record UnitAssignmentDto(
    Guid Id,
    Guid PropertyUnitId,
    Guid UserId,
    string Role,
    DateTime CreatedAtUtc
);
