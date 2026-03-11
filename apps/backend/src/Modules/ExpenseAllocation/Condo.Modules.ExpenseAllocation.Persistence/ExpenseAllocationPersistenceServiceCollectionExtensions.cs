using Condo.Modules.ExpenseAllocation.Application.Abstractions;
using Condo.Modules.ExpenseAllocation.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Condo.Modules.ExpenseAllocation.Persistence;

public static class ExpenseAllocationPersistenceServiceCollectionExtensions
{
    public static IServiceCollection AddExpenseAllocationPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ExpenseAllocationDatabase")
            ?? throw new InvalidOperationException("Connection string 'ExpenseAllocationDatabase' was not found.");

        services.AddDbContext<ExpenseAllocationDbContext>(options =>
        {
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.MigrationsHistoryTable("__ef_migrations_history", "expense_allocation");
            });
        });

        services.AddScoped<IExpenseRepository, ExpenseRepository>();
        services.AddScoped<IExpenseAllocationRepository, ExpenseAllocationRepository>();
        return services;
    }
}
