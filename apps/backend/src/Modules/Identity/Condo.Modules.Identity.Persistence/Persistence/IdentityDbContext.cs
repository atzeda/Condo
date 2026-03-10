using Condo.Modules.Identity.Domain.Assignments;
using Condo.Modules.Identity.Domain.Invitations;
using Condo.Modules.Identity.Domain.Memberships;
using Microsoft.EntityFrameworkCore;

namespace Condo.Modules.Identity.Persistence.Persistence;

public sealed class IdentityDbContext(DbContextOptions<IdentityDbContext> options) : DbContext(options)
{
    public DbSet<Invitation> Invitations => Set<Invitation>();
    public DbSet<BuildingMembership> BuildingMemberships => Set<BuildingMembership>();
    public DbSet<UnitAssignment> UnitAssignments => Set<UnitAssignment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("identity");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IdentityDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
