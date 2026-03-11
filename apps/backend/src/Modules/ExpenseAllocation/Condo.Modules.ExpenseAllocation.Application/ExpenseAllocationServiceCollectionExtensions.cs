using Microsoft.Extensions.DependencyInjection;

namespace Condo.Modules.ExpenseAllocation.Application;

public static class ExpenseAllocationServiceCollectionExtensions
{
    public static IServiceCollection AddExpenseAllocationApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateExpenseHandler>();
        services.AddScoped<GetExpenseByIdHandler>();
        services.AddScoped<ListExpensesByBuildingHandler>();
        services.AddScoped<ListExpenseAllocationsByExpenseHandler>();
        services.AddScoped<PreviewAllocationHandler>();
        services.AddScoped<FinalizeExpenseAllocationHandler>();
        return services;
    }
}
