using SecureHive.ErrorOr;

namespace SecureHive.EntityFramework.Abstractions;

public interface ICache;

public interface ICache<TEntity, in TIdentifier> : ICache
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
{
    ValueTask<ErrorOr<TEntity>> GetAsync(TIdentifier id, CancellationToken cancellationToken = default);

    ValueTask<ErrorOr<IList<TEntity>>> GetAsync(IReadOnlyList<TIdentifier> ids, CancellationToken cancellationToken = default);

    ValueTask<bool> ExistsAsync(TIdentifier id, CancellationToken cancellationToken = default);

    ValueTask<IList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
}
