using Condo.BuildingBlocks.Hosting;
using Condo.Contracts.Grpc.Identity;
using Condo.Modules.Identity.Application.Assignments.ListUnitAssignments;
using Grpc.Core;

namespace Condo.Services.Identity.Api.Grpc;

internal sealed class AssignmentReaderGrpcService : AssignmentReader.AssignmentReaderBase
{
    private readonly ListUnitAssignmentsHandler _listUnitAssignmentsHandler;

    public AssignmentReaderGrpcService(ListUnitAssignmentsHandler listUnitAssignmentsHandler)
    {
        _listUnitAssignmentsHandler = listUnitAssignmentsHandler;
    }

    public override async Task<ListUnitAssignmentsResponse> ListUnitAssignments(ListUnitAssignmentsRequest request, ServerCallContext context)
    {
        var unitId = GrpcContractSerialization.ParseGuid(request.UnitId, "unit_id");
        var assignments = await _listUnitAssignmentsHandler.Handle(unitId, context.CancellationToken);

        var response = new ListUnitAssignmentsResponse();
        response.Assignments.AddRange(assignments.Select(assignment => new UnitAssignment
        {
            UserId = assignment.UserId.ToString(),
            Role = assignment.Role
        }));

        return response;
    }
}
