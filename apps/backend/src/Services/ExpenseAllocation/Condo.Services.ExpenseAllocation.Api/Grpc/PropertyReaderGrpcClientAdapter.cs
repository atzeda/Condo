using Condo.Contracts.Grpc.Property;
using Condo.Modules.ExpenseAllocation.Application.Abstractions;

namespace Condo.Services.ExpenseAllocation.Api.Grpc;

internal sealed class PropertyReaderGrpcClientAdapter : IPropertyReadService
{
    private readonly PropertyReader.PropertyReaderClient _client;

    public PropertyReaderGrpcClientAdapter(PropertyReader.PropertyReaderClient client)
    {
        _client = client;
    }

    public async Task<bool> BuildingExistsAsync(Guid buildingId, CancellationToken cancellationToken = default)
    {
        var response = await _client.GetBuildingAsync(
            new GetBuildingRequest { BuildingId = buildingId.ToString() },
            cancellationToken: cancellationToken);

        return response.Exists;
    }

    public async Task<IReadOnlyList<PropertyUnitAllocationSnapshot>> ListPropertyUnitsByBuildingIdAsync(Guid buildingId, CancellationToken cancellationToken = default)
    {
        var response = await _client.ListUnitsByBuildingAsync(
            new ListUnitsByBuildingRequest { BuildingId = buildingId.ToString() },
            cancellationToken: cancellationToken);

        return response.Units
            .Select(unit => new PropertyUnitAllocationSnapshot(
                Guid.Parse(unit.UnitId),
                unit.UnitNumber,
                (decimal)unit.OwnershipShare,
                unit.IsClosed))
            .ToList();
    }
}
