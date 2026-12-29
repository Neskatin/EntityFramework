namespace SecureHive.EntityFramework.Abstractions;

public interface IQuery;

public interface IQuery<TEntity, in TIdentifier> : IQuery
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
{
    Task<TEntity?> GetByIdAsync(TIdentifier id, CancellationToken cancellationToken = default);

    Task<IList<TEntity>> GetByIdsAsync(IReadOnlyList<TIdentifier> ids, CancellationToken cancellationToken = default);

    Task<IList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
}

