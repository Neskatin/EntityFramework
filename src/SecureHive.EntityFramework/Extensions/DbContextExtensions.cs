using Microsoft.EntityFrameworkCore;
using SecureHive.EntityFramework.Abstractions;

namespace SecureHive.EntityFramework.Extensions;

public static class DbContextExtensions
{
    public static async ValueTask<TEntity?> FindUnfilteredAsync<TEntity, TIdentifier>(
        this DbSet<TEntity> set,
        TIdentifier id,
        CancellationToken cancellationToken = default
    )
        where TEntity : class, IEntity<TIdentifier>
        where TIdentifier : struct, IEquatable<TIdentifier> =>
        set.Local.SingleOrDefault(e => e.Id.Equals(id)) ??
        await set.IgnoreQueryFilters().Where(x => x.Id.Equals(id)).SingleOrDefaultAsync(cancellationToken);

    public static async ValueTask<List<TEntity>> FindAsync<TEntity, TIdentifier>(
        this DbSet<TEntity> set,
        IReadOnlyList<TIdentifier> ids,
        CancellationToken cancellationToken = default
    )
        where TEntity : class, IEntity<TIdentifier>
        where TIdentifier : struct, IEquatable<TIdentifier>
    {
        if (ids.Count == 0)
            return [];

        // Check the local cache for already-tracked entities
        var idSet = ids.ToHashSet();
        var tracked = set.Local.Where(e => idSet.Contains(e.Id)).ToList();

        // Query the database only for the missing ones
        var trackedIds = tracked.Select(e => e.Id).ToHashSet();
        var missingIds = ids.Where(id => !trackedIds.Contains(id)).ToList();

        if (missingIds.Count <= 0)
            return tracked;

        var fetched = await set
            .Where(x => missingIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        tracked.AddRange(fetched);

        return tracked;
    }

    public static async ValueTask<List<TEntity>> FindUnfilteredAsync<TEntity, TIdentifier>(
        this DbSet<TEntity> set,
        IReadOnlyList<TIdentifier> ids,
        CancellationToken cancellationToken = default
    )
        where TEntity : class, IEntity<TIdentifier>
        where TIdentifier : struct, IEquatable<TIdentifier>
    {
        if (ids.Count == 0)
            return [];

        // Check the local cache for already-tracked entities
        var idSet = ids.ToHashSet();
        var tracked = set.Local.Where(e => idSet.Contains(e.Id)).ToList();

        // Query the database only for the missing ones
        var trackedIds = tracked.Select(e => e.Id).ToHashSet();
        var missingIds = ids.Where(id => !trackedIds.Contains(id)).ToList();

        if (missingIds.Count <= 0)
            return tracked;

        var fetched = await set
            .IgnoreQueryFilters()
            .Where(x => missingIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        tracked.AddRange(fetched);

        return tracked;
    }
}
