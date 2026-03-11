using Condo.BuildingBlocks.Hosting;
using Condo.Contracts.Grpc.Property;
using Condo.Modules.Property.Application.Buildings.GetBuildingById;
using Condo.Modules.Property.Application.PropertyUnits.ListPropertyUnitsByBuilding;
using Grpc.Core;

namespace Condo.Services.Property.Api.Grpc;

internal sealed class PropertyReaderGrpcService : PropertyReader.PropertyReaderBase
{
    private readonly GetBuildingByIdHandler _getBuildingByIdHandler;
    private readonly ListPropertyUnitsByBuildingHandler _listPropertyUnitsByBuildingHandler;

    public PropertyReaderGrpcService(
        GetBuildingByIdHandler getBuildingByIdHandler,
        ListPropertyUnitsByBuildingHandler listPropertyUnitsByBuildingHandler)
    {
        _getBuildingByIdHandler = getBuildingByIdHandler;
        _listPropertyUnitsByBuildingHandler = listPropertyUnitsByBuildingHandler;
    }

    public override async Task<GetBuildingResponse> GetBuilding(GetBuildingRequest request, ServerCallContext context)
    {
        var buildingId = GrpcContractSerialization.ParseGuid(request.BuildingId, "building_id");
        var building = await _getBuildingByIdHandler.Handle(new GetBuildingByIdQuery(buildingId), context.CancellationToken);

        return new GetBuildingResponse
        {
            BuildingId = request.BuildingId,
            Exists = building is not null
        };
    }

    public override async Task<ListUnitsByBuildingResponse> ListUnitsByBuilding(ListUnitsByBuildingRequest request, ServerCallContext context)
    {
        var buildingId = GrpcContractSerialization.ParseGuid(request.BuildingId, "building_id");
        var units = await _listPropertyUnitsByBuildingHandler.Handle(buildingId, context.CancellationToken);

        var response = new ListUnitsByBuildingResponse();
        response.Units.AddRange(units.Select(unit => new PropertyUnit
        {
            UnitId = unit.Id.ToString(),
            UnitNumber = unit.UnitNumber,
            OwnershipShare = Convert.ToDouble(unit.OwnershipShare),
            IsClosed = unit.IsClosed
        }));

        return response;
    }
}
