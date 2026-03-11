using Condo.Modules.ExpenseAllocation.Application;
using Condo.Modules.ExpenseAllocation.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Condo.Modules.ExpenseAllocation.Infrastructure;

public static class ExpenseAllocationInfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddExpenseAllocationModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddExpenseAllocationApplication();
        services.AddExpenseAllocationPersistence(configuration);
        return services;
    }

    public static IServiceCollection AddExpenseAllocationInfrastructure(this IServiceCollection services)
    {
        return services;
    }
}
