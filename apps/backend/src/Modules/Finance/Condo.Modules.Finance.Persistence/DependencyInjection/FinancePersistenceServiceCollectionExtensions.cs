using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Persistence.Persistence;
using Condo.Modules.Finance.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Condo.Modules.Finance.Persistence;

public static class FinancePersistenceServiceCollectionExtensions
{
    public static IServiceCollection AddFinancePersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("LedgerDatabase")
            ?? throw new InvalidOperationException("Connection string 'LedgerDatabase' was not found.");

        services.AddDbContext<FinanceDbContext>(options =>
        {
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.MigrationsHistoryTable("__ef_migrations_history", "ledger");
            });
        });

        services.AddScoped<ILiabilityRepository, LiabilityRepository>();
        services.AddScoped<ILedgerEntryRepository, LedgerEntryRepository>();
        services.AddScoped<IPaymentTransactionRepository, PaymentTransactionRepository>();
        services.AddScoped<IReserveFundTransactionRepository, ReserveFundTransactionRepository>();
        return services;
    }
}
