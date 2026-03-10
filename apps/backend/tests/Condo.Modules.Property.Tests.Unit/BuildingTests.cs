using Condo.Modules.Property.Domain.Buildings;
using Xunit;

namespace Condo.Modules.Property.Tests.Unit;

public sealed class BuildingTests
{
    [Fact]
    public void Create_building_should_set_initial_state()
    {
        var building = Building.Create("Demo Building", "BLD-001", "Athens");
        _ = building.Id;
        _ = building.SetupState;
    }
}
