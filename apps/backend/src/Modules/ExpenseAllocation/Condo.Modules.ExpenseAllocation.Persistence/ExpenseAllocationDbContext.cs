using Microsoft.EntityFrameworkCore;
using Condo.Modules.ExpenseAllocation.Domain;

namespace Condo.Modules.ExpenseAllocation.Persistence;

public sealed class ExpenseAllocationDbContext(DbContextOptions<ExpenseAllocationDbContext> options) : DbContext(options)
{
    public DbSet<Expense> Expenses => Set<Expense>();
}