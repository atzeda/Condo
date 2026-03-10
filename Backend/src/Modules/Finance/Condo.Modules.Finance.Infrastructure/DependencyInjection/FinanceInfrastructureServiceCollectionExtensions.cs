using Condo.Modules.Finance.Application;
using Condo.Modules.Finance.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Condo.Modules.Finance.Infrastructure;

public static class FinanceInfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddFinanceModule(this IServiceCollection services)
    {
        services.AddFinanceApplication();
        services.AddFinancePersistence();
        services.AddFinanceInfrastructure();
        return services;
    }

    public static IServiceCollection AddFinanceInfrastructure(this IServiceCollection services)
    {
        return services;
    }
}
