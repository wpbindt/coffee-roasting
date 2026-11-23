namespace CoffeeRoasting.Repository;

public sealed class InMemoryDatabase
{
    readonly Dictionary<Type, object> tables = new();

    internal Dictionary<TEntityId, TEntity> Read<TEntityId, TEntity>()
    where TEntityId : notnull
    {
        if (!tables.TryGetValue(typeof(TEntity), out var table)) return new Dictionary<TEntityId, TEntity>();
        return new Dictionary<TEntityId, TEntity>((Dictionary<TEntityId, TEntity>)table);
    }

    internal void Write(Type entityType, object table)
    {
        tables[entityType] = table;
    }
}
