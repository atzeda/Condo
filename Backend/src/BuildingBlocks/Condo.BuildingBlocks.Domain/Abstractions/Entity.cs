namespace Condo.BuildingBlocks.Domain.Abstractions;

public abstract class Entity
{
    public Guid Id { get; protected set; }
}
