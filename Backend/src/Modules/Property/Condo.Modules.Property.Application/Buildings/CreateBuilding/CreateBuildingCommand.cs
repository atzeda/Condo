using Condo.BuildingBlocks.Application.Abstractions;

namespace Condo.Modules.Property.Application.Buildings.CreateBuilding;

public sealed record CreateBuildingCommand(string Name, string BuildingCode, string? AddressLine) : ICommand<Guid>;
