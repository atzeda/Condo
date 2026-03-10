using Condo.Modules.Finance.Application.Abstractions;
using Condo.Modules.Finance.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Condo.Modules.Finance.Persistence;

public static class FinancePersistenceServiceCollectionExtensions
{
    public static IServiceCollection AddFinancePersistence(this IServiceCollection services)
    {
        services.AddSingleton<InMemoryFinanceStore>();
        services.AddScoped<ILiabilityRepository, InMemoryLiabilityRepository>();
        services.AddScoped<ILedgerEntryRepository, InMemoryLedgerEntryRepository>();
        services.AddScoped<IPaymentTransactionRepository, InMemoryPaymentTransactionRepository>();
        services.AddScoped<IReserveFundTransactionRepository, InMemoryReserveFundTransactionRepository>();
        return services;
    }
}
