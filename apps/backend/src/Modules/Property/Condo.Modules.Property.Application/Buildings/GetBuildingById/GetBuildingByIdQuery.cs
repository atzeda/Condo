using Condo.BuildingBlocks.Application.Abstractions;
using Condo.Modules.Property.Contracts.Buildings;

namespace Condo.Modules.Property.Application.Buildings.GetBuildingById;

public sealed record GetBuildingByIdQuery(Guid BuildingId) : IQuery<BuildingDto?>;
