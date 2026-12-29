namespace SecureHive.EntityFramework.Abstractions;

public interface IStore;

public interface IStore<TEntity, in TIdentifier> : IStore
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
{
    Task<bool> ExistsAsync(TIdentifier id, CancellationToken cancellationToken = default);

    Task<IList<TEntity>> LoadAsync(IReadOnlyList<TIdentifier> ids, CancellationToken cancellationToken = default);

    Task<TEntity?> LoadAsync(TIdentifier id, CancellationToken cancellationToken = default);

    void Add(TEntity entity);

    void AddRange(IReadOnlyList<TEntity> entities);

    void SoftRemove<TSoftDeleteEntity>(TSoftDeleteEntity entity)
        where TSoftDeleteEntity : class, TEntity, ISoftDelete;

    void SoftRemoveRange<TSoftDeleteEntity>(IReadOnlyList<TSoftDeleteEntity> entities)
        where TSoftDeleteEntity : class, TEntity, ISoftDelete;

    void Remove(TEntity entity);

    void RemoveRange(IReadOnlyList<TEntity> entities);
}

