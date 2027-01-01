using Microsoft.EntityFrameworkCore;
using SecureHive.EntityFramework.Abstractions;
using SecureHive.EntityFramework.Contracts;

namespace SecureHive.EntityFramework.Implementations;

public class EntityQuery<TEntity, TIdentifier> : IQuery<TEntity, TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
{
    protected readonly IDbContext DbContext;

    public EntityQuery(IDbContext dbContext) => DbContext = dbContext;

    public async Task<TEntity?> GetAsync(TIdentifier id, CancellationToken cancellationToken = default) =>
        await DbContext.Set<TEntity>().AsNoTracking().FirstOrDefaultAsync(x => x.Id.Equals(id), cancellationToken);

    public async Task<IList<TEntity>> GetAsync(IReadOnlyList<TIdentifier> ids, CancellationToken cancellationToken = default) =>
        await DbContext.Set<TEntity>().AsNoTracking().Where(x => ids.Contains(x.Id)).ToListAsync(cancellationToken);

    public async ValueTask<bool> ExistsAsync(TIdentifier id, CancellationToken cancellationToken = default) =>
        await DbContext.Set<TEntity>().AsNoTracking().AnyAsync(x => x.Id.Equals(id), cancellationToken);

    public async Task<IList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await DbContext.Set<TEntity>().AsNoTracking().ToListAsync(cancellationToken);
}
