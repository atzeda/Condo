using Condo.Modules.Finance.Domain.Liabilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Condo.Modules.Finance.Persistence.Persistence.Configurations;

public sealed class LiabilityConfiguration : IEntityTypeConfiguration<Liability>
{
    public void Configure(EntityTypeBuilder<Liability> builder)
    {
        builder.ToTable("liabilities");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ChargeTarget)
            .HasConversion<string>()
            .HasMaxLength(32);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(32);

        builder.Property(x => x.UnitNumber)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.OriginalAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.RemainingAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.DueDateUtc)
            .IsRequired();

        builder.HasIndex(x => x.BuildingId);
        builder.HasIndex(x => x.UnitId);
        builder.HasIndex(x => x.ExpenseId);
    }
}
