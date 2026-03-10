using Condo.Modules.Identity.Application.Abstractions.Repositories;
using Condo.Modules.Identity.Persistence.Persistence;
using Condo.Modules.Identity.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Condo.Modules.Identity.Persistence;

public static class IdentityPersistenceServiceCollectionExtensions
{
    public static IServiceCollection AddIdentityPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("IdentityDatabase")
                               ?? configuration.GetConnectionString("PropertyDatabase")
                               ?? throw new InvalidOperationException("Connection string 'IdentityDatabase' was not found.");

        services.AddDbContext<IdentityDbContext>(options =>
        {
            options.UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations_history", "identity"));
        });

        services.AddScoped<IInvitationRepository, InvitationRepository>();
        services.AddScoped<IBuildingMembershipRepository, BuildingMembershipRepository>();
        services.AddScoped<IUnitAssignmentRepository, UnitAssignmentRepository>();

        return services;
    }
}
