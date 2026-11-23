namespace CoffeeRoasting.Repository;

public sealed class InMemoryDatabase
{
    readonly Dictionary<Partition, object> tables = new();

    internal Dictionary<TEntityId, TEntity> Read<TEntityId, TEntity>(Partition partition)
    where TEntityId : notnull
    {
        if (!tables.TryGetValue(partition, out var table)) return new Dictionary<TEntityId, TEntity>();
        return new Dictionary<TEntityId, TEntity>((Dictionary<TEntityId, TEntity>)table);
    }

    internal void Write(Partition partition, object table)
    {
        tables[partition] = table;
    }
}

internal readonly record struct Partition(Type EntityType, object? Tenant);
