using Condo.Modules.Orchestration.Application.Billing;
using Microsoft.Extensions.DependencyInjection;

namespace Condo.Modules.Orchestration.Application;

public static class OrchestrationApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddOrchestrationApplication(this IServiceCollection services)
    {
        services.AddScoped<RunExpenseBillingWorkflowHandler>();
        return services;
    }
}
