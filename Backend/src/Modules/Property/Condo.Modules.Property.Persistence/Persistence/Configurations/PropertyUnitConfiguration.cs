using Condo.Modules.Property.Domain.PropertyUnits;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Condo.Modules.Property.Persistence.Persistence.Configurations;

public sealed class PropertyUnitConfiguration : IEntityTypeConfiguration<PropertyUnit>
{
    public void Configure(EntityTypeBuilder<PropertyUnit> builder)
    {
        builder.ToTable("property_units", "property");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.BuildingId).IsRequired();
        builder.Property(x => x.UnitNumber).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Type).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.OwnershipShare).HasPrecision(10, 4).IsRequired();
        builder.Property(x => x.IsClosed).IsRequired();

        builder.HasIndex(x => new { x.BuildingId, x.UnitNumber }).IsUnique();
    }
}
