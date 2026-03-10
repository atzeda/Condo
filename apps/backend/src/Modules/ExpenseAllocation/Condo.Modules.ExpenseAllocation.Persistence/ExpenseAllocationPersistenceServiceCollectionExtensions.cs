using Condo.Modules.ExpenseAllocation.Application.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Condo.Modules.ExpenseAllocation.Persistence;

public static class ExpenseAllocationPersistenceServiceCollectionExtensions
{
    public static IServiceCollection AddExpenseAllocationPersistence(this IServiceCollection services)
    {
        services.AddSingleton<InMemoryExpenseStore>();
        services.AddScoped<IExpenseRepository, InMemoryExpenseRepository>();
        services.AddScoped<IExpenseAllocationRepository, InMemoryExpenseAllocationRepository>();
        return services;
    }
}
