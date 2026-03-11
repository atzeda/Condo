using Condo.Modules.ExpenseAllocation.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Condo.Modules.ExpenseAllocation.Persistence.Persistence.Configurations;

public sealed class ExpenseAllocationRecordConfiguration : IEntityTypeConfiguration<ExpenseAllocationRecord>
{
    public void Configure(EntityTypeBuilder<ExpenseAllocationRecord> builder)
    {
        builder.ToTable("expense_allocations");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.UnitNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.OwnershipShareSnapshot)
            .HasPrecision(18, 4);

        builder.Property(x => x.AllocatedAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => x.ExpenseId);
        builder.HasIndex(x => x.UnitId);
    }
}
