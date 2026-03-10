using Condo.Modules.Property.Application.Abstractions;
using Condo.Modules.Property.Application.Abstractions.Repositories;
using Condo.Modules.Property.Persistence.Persistence;
using Condo.Modules.Property.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Condo.Modules.Property.Persistence;

public static class PropertyPersistenceServiceCollectionExtensions
{
    public static IServiceCollection AddPropertyPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PropertyDatabase")
                               ?? throw new InvalidOperationException("Connection string 'PropertyDatabase' was not found.");

        services.AddDbContext<PropertyDbContext>(options =>
        {
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.MigrationsHistoryTable("__ef_migrations_history", "property");
            });
        });

        services.AddScoped<IBuildingRepository, BuildingRepository>();
        services.AddScoped<IPropertyUnitRepository, PropertyUnitRepository>();

        return services;
    }
}