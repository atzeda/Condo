using Condo.Modules.Finance.Application;
using Condo.Modules.Finance.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Condo.Modules.Finance.Infrastructure;

public static class FinanceInfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddFinanceModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddFinanceApplication();
        services.AddFinancePersistence(configuration);
        services.AddFinanceInfrastructure();
        return services;
    }

    public static IServiceCollection AddFinanceInfrastructure(this IServiceCollection services)
    {
        return services;
    }
}
