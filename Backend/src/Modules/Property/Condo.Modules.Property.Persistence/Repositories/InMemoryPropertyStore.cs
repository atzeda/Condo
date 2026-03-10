using Condo.Modules.Property.Domain.Buildings;
using Condo.Modules.Property.Domain.PropertyUnits;

namespace Condo.Modules.Property.Persistence.Repositories;

public sealed class InMemoryPropertyStore { public List<Building> Buildings { get; } = []; public List<PropertyUnit> Units { get; } = []; }
