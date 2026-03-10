using Condo.Modules.Finance.Domain.Ledger;
using Condo.Modules.Finance.Domain.Payments;
using Condo.Modules.Finance.Domain.Liabilities;
using Condo.Modules.Finance.Domain.ReserveFund;

namespace Condo.Modules.Finance.Persistence;

public sealed class InMemoryFinanceStore
{
    public List<Liability> Liabilities { get; } = new();
    public List<PaymentTransaction> Payments { get; } = new();
    public List<LedgerEntry> LedgerEntries { get; } = new();
    public List<ReserveFundTransaction> ReserveFundTransactions { get; } = new();
}