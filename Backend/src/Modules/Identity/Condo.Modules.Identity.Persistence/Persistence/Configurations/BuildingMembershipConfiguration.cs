using Condo.Modules.Identity.Domain.Memberships;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Condo.Modules.Identity.Persistence.Persistence.Configurations;

public sealed class BuildingMembershipConfiguration : IEntityTypeConfiguration<BuildingMembership>
{
    public void Configure(EntityTypeBuilder<BuildingMembership> builder)
    {
        builder.ToTable("building_memberships", "identity");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Role).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.HasIndex(x => new { x.BuildingId, x.UserId, x.Role }).IsUnique();
    }
}
