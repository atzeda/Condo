using Condo.BuildingBlocks.Authentication;
using Condo.Modules.ExpenseAllocation.Application;
using Condo.Modules.ExpenseAllocation.Infrastructure;
using Condo.Modules.ExpenseAllocation.Persistence;
using Condo.Modules.Finance.Application;
using Condo.Modules.Finance.Infrastructure;
using Condo.Modules.Finance.Persistence;
using Condo.Modules.Identity.Application;
using Condo.Modules.Identity.Infrastructure;
using Condo.Modules.Identity.Persistence;
using Condo.Modules.Orchestration.Application;
using Condo.Modules.Orchestration.Infrastructure;
using Condo.Modules.Property.Application;
using Condo.Modules.Property.Infrastructure;
using Condo.Modules.Property.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Condo.Api.Configuration;

public static class ApiServiceCollectionExtensions
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddProblemDetails();

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.SuppressMapClientErrors = false;
        });

        return services;
    }

    public static IServiceCollection AddCondoAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCondoAuthenticationCore(configuration);
        return services;
    }

    public static IServiceCollection AddPropertyModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPropertyApplication();
        services.AddPropertyPersistence(configuration);
        services.AddPropertyInfrastructure();
        return services;
    }

    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddIdentityApplication();
        services.AddIdentityPersistence(configuration);
        services.AddIdentityInfrastructure();
        return services;
    }

    public static IServiceCollection AddExpenseAllocationModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddExpenseAllocationApplication();
        services.AddExpenseAllocationPersistence(configuration);
        services.AddExpenseAllocationInfrastructure();
        return services;
    }

    public static IServiceCollection AddFinanceModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddFinanceApplication();
        services.AddFinancePersistence(configuration);
        services.AddFinanceInfrastructure();
        return services;
    }

    public static IServiceCollection AddOrchestrationModule(this IServiceCollection services)
    {
        services.AddOrchestrationApplication();
        services.AddOrchestrationInfrastructure();
        return services;
    }
}
