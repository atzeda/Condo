using Condo.Modules.Property.Application.Buildings.ListBuildings;
using Condo.Modules.Property.Application.Buildings.UpdateBuilding;
using Condo.Modules.Property.Application.PropertyUnits.CreatePropertyUnit;
using Condo.Modules.Property.Application.PropertyUnits.GetPropertyUnitById;
using Condo.Modules.Property.Application.PropertyUnits.ListPropertyUnitsByBuilding;
using Condo.Modules.Property.Application.PropertyUnits.UpdatePropertyUnit;
using Microsoft.Extensions.DependencyInjection;

namespace Condo.Modules.Property.Application;

public static class PropertyApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddPropertyApplication(this IServiceCollection services)
    {
        services.AddScoped<Buildings.CreateBuilding.CreateBuildingHandler>();
        services.AddScoped<Buildings.GetBuildingById.GetBuildingByIdHandler>();
        services.AddScoped<ListBuildingsHandler>();
        services.AddScoped<UpdateBuildingHandler>();

        services.AddScoped<CreatePropertyUnitHandler>();
        services.AddScoped<ListPropertyUnitsByBuildingHandler>();
        services.AddScoped<GetPropertyUnitByIdHandler>();
        services.AddScoped<UpdatePropertyUnitHandler>();

        return services;
    }
}
