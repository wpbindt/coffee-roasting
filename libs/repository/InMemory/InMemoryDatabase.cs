namespace CoffeeRoasting.Repository;

public sealed class InMemoryDatabase
{
    readonly object gate = new();
    readonly Dictionary<Partition, object> tables = new();

    internal Dictionary<TEntityId, TEntity> Read<TEntityId, TEntity>(Partition partition)
    where TEntityId : notnull
    {
        lock (gate)
        {
            if (!tables.TryGetValue(partition, out var table)) return new Dictionary<TEntityId, TEntity>();
            return new Dictionary<TEntityId, TEntity>((Dictionary<TEntityId, TEntity>)table);
        }
    }

    internal void Merge<TEntityId, TEntity>(Partition partition, Dictionary<TEntityId, TEntity> entities)
    where TEntityId : notnull
    {
        lock (gate)
        {
            if (!tables.TryGetValue(partition, out var table))
            {
                table = new Dictionary<TEntityId, TEntity>();
                tables.Add(partition, table);
            }

            var stored = (Dictionary<TEntityId, TEntity>)table;
            foreach (var (id, entity) in entities) stored[id] = entity;
        }
    }
}

internal readonly record struct Partition(Type EntityType, object? Tenant);
