using Condo.Modules.Identity.Application.Abstractions.Repositories;
using Condo.Modules.Identity.Contracts.Assignments;

namespace Condo.Modules.Identity.Application.Assignments.ListUnitAssignments;

public sealed class ListUnitAssignmentsHandler
{
    private readonly IUnitAssignmentRepository _unitAssignmentRepository;

    public ListUnitAssignmentsHandler(IUnitAssignmentRepository unitAssignmentRepository)
    {
        _unitAssignmentRepository = unitAssignmentRepository;
    }

    public Task<IReadOnlyList<UnitAssignmentDto>> Handle(Guid unitId, CancellationToken cancellationToken)
        => _unitAssignmentRepository.ListByUnitIdAsync(unitId, cancellationToken);
}
