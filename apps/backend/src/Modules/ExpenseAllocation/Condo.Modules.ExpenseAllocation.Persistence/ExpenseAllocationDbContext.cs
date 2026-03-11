using Microsoft.EntityFrameworkCore;
using Condo.Modules.ExpenseAllocation.Domain;

namespace Condo.Modules.ExpenseAllocation.Persistence;

public sealed class ExpenseAllocationDbContext(DbContextOptions<ExpenseAllocationDbContext> options) : DbContext(options)
{
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<ExpenseAllocationRecord> ExpenseAllocations => Set<ExpenseAllocationRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("expense_allocation");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ExpenseAllocationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
