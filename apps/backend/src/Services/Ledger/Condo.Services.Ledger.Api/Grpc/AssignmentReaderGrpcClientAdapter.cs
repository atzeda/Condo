using Condo.Contracts.Grpc.Identity;
using Condo.Modules.Finance.Application.Abstractions;

namespace Condo.Services.Ledger.Api.Grpc;

internal sealed class AssignmentReaderGrpcClientAdapter : IUnitAssignmentReadService
{
    private readonly AssignmentReader.AssignmentReaderClient _client;

    public AssignmentReaderGrpcClientAdapter(AssignmentReader.AssignmentReaderClient client)
    {
        _client = client;
    }

    public async Task<IReadOnlyList<UnitAssignmentSnapshot>> ListByUnitIdAsync(Guid unitId, CancellationToken cancellationToken = default)
    {
        var response = await _client.ListUnitAssignmentsAsync(
            new ListUnitAssignmentsRequest { UnitId = unitId.ToString() },
            cancellationToken: cancellationToken);

        return response.Assignments
            .Select(assignment => new UnitAssignmentSnapshot(
                Guid.Parse(assignment.UserId),
                assignment.Role.Trim().ToLowerInvariant() switch
                {
                    "owner" => UnitAssignmentRole.Owner,
                    "tenant" => UnitAssignmentRole.Tenant,
                    _ => UnitAssignmentRole.Unknown
                }))
            .ToList();
    }
}
