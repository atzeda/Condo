using Condo.Modules.Property.Domain.Buildings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Condo.Modules.Property.Persistence.Persistence.Configurations;

public sealed class BuildingConfiguration : IEntityTypeConfiguration<Building>
{
    public void Configure(EntityTypeBuilder<Building> builder)
    {
        builder.ToTable("buildings", "property");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.BuildingCode).HasMaxLength(50).IsRequired();
        builder.Property(x => x.AddressLine).HasMaxLength(500);
        builder.Property(x => x.SetupState).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.CreatedAtUtc).IsRequired();

        builder.HasIndex(x => x.BuildingCode).IsUnique();

        builder.Metadata.FindNavigation(nameof(Building.Units))?.SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}
