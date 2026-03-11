using Condo.Modules.Finance.Domain.ReserveFund;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Condo.Modules.Finance.Persistence.Persistence.Configurations;

public sealed class ReserveFundTransactionConfiguration : IEntityTypeConfiguration<ReserveFundTransaction>
{
    public void Configure(EntityTypeBuilder<ReserveFundTransaction> builder)
    {
        builder.ToTable("reserve_fund_transactions");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(32);

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2);

        builder.Property(x => x.Note)
            .HasMaxLength(400)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => x.BuildingId);
    }
}
