using Condo.Modules.Finance.Application.Ledger;
using Condo.Modules.Finance.Application.Liabilities;
using Condo.Modules.Finance.Application.Notices;
using Condo.Modules.Finance.Application.Payments;
using Condo.Modules.Finance.Application.ReserveFund;
using Microsoft.Extensions.DependencyInjection;

namespace Condo.Modules.Finance.Application;

public static class FinanceApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddFinanceApplication(this IServiceCollection services)
    {
        services.AddScoped<GenerateLiabilitiesFromExpenseHandler>();
        services.AddScoped<ListLiabilitiesByBuildingHandler>();
        services.AddScoped<ListLiabilitiesByUnitHandler>();
        services.AddScoped<ListPaymentNoticesByBuildingHandler>();
        services.AddScoped<ListPaymentNoticesByUnitHandler>();
        services.AddScoped<GetUnitLedgerHandler>();
        services.AddScoped<RegisterPaymentHandler>();
        services.AddScoped<GetReserveFundBalanceHandler>();
        services.AddScoped<ListReserveFundTransactionsHandler>();
        services.AddScoped<AddReserveFundDepositHandler>();
        services.AddScoped<AddReserveFundWithdrawalHandler>();
        return services;
    }
}
