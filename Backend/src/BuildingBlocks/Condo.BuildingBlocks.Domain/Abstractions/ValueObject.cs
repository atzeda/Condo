namespace Condo.BuildingBlocks.Domain.Abstractions;

public abstract class ValueObject
{
    protected abstract IEnumerable<object?> GetAtomicValues();
    public override bool Equals(object? obj) => obj is ValueObject other && GetType() == obj.GetType() && GetAtomicValues().SequenceEqual(other.GetAtomicValues());
    public override int GetHashCode() => GetAtomicValues().Aggregate(0, (hash, value) => HashCode.Combine(hash, value));
}
