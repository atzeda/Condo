using Condo.Modules.Finance.Domain.Ledger;
using Condo.Modules.Finance.Domain.Liabilities;
using Condo.Modules.Finance.Domain.Payments;
using Condo.Modules.Finance.Domain.ReserveFund;
using Microsoft.EntityFrameworkCore;

namespace Condo.Modules.Finance.Persistence.Persistence;

public sealed class FinanceDbContext(DbContextOptions<FinanceDbContext> options) : DbContext(options)
{
    public DbSet<Liability> Liabilities => Set<Liability>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();
    public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();
    public DbSet<ReserveFundTransaction> ReserveFundTransactions => Set<ReserveFundTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("ledger");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FinanceDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
