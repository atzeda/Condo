using Condo.Modules.Property.Domain.Buildings;
using Condo.Modules.Property.Domain.PropertyUnits;
using Microsoft.EntityFrameworkCore;

namespace Condo.Modules.Property.Persistence.Persistence;

public sealed class PropertyDbContext(DbContextOptions<PropertyDbContext> options) : DbContext(options)
{
    public DbSet<Building> Buildings => Set<Building>();
    public DbSet<PropertyUnit> PropertyUnits => Set<PropertyUnit>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("property");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PropertyDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
