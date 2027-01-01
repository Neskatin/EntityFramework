using Microsoft.EntityFrameworkCore;
using SecureHive.EntityFramework.Abstractions;
using SecureHive.EntityFramework.Contracts;
using SecureHive.EntityFramework.Exceptions;
using SecureHive.EntityFramework.Extensions;

namespace SecureHive.EntityFramework.Implementations;

public class EntityStore<TEntity, TIdentifier> : IStore<TEntity, TIdentifier>
    where TEntity : class, IEntity<TIdentifier>
    where TIdentifier : struct, IEquatable<TIdentifier>
{
    protected readonly IDbContext DbContext;
    protected readonly TimeProvider TimeProvider;
    protected readonly ITenantProvider? TenantProvider;
    protected readonly IUnitProvider? UnitProvider;
    protected readonly IDepartmentProvider? DepartmentProvider;

    public EntityStore(
        IDbContext dbContext,
        TimeProvider timeProvider,
        ITenantProvider? tenantProvider = null,
        IUnitProvider? unitProvider = null,
        IDepartmentProvider? departmentProvider = null
    )
    {
        DbContext = dbContext;
        TimeProvider = timeProvider;
        TenantProvider = tenantProvider;
        UnitProvider = unitProvider;
        DepartmentProvider = departmentProvider;
    }

    public async Task<bool> ExistsAsync(TIdentifier id, CancellationToken cancellationToken = default) =>
        await DbContext.Set<TEntity>().AsNoTracking().AnyAsync(x => x.Id.Equals(id), cancellationToken);

    public async Task<IList<TEntity>> LoadAsync(IReadOnlyList<TIdentifier> ids, CancellationToken cancellationToken = default) =>
        await DbContext.Set<TEntity>().FindAsync<TEntity, TIdentifier>(ids, cancellationToken);

    public async Task<TEntity?> LoadAsync(TIdentifier id, CancellationToken cancellationToken = default) =>
        await DbContext.Set<TEntity>().FindAsync([id], cancellationToken);

    public void Add(TEntity entity)
    {
        // ReSharper disable once SuspiciousTypeConversion.Global
        if (entity is ITenantEntity tenantEntity)
            tenantEntity.TenantId = TenantProvider?.TenantId ?? throw new MissingImplementationException(nameof(ITenantProvider));

        // ReSharper disable once SuspiciousTypeConversion.Global
        if (entity is IUnitEntity unitEntity)
            unitEntity.UnitId = UnitProvider?.UnitId ?? throw new MissingImplementationException(nameof(IUnitProvider));

        // ReSharper disable once SuspiciousTypeConversion.Global
        if (entity is IDepartmentEntity departmentEntity)
            departmentEntity.DepartmentId =
                DepartmentProvider?.DepartmentId ?? throw new MissingImplementationException(nameof(IDepartmentProvider));

        DbContext.Set<TEntity>().Add(entity);
    }

    public void AddRange(IReadOnlyList<TEntity> entities)
    {
        foreach (var entity in entities)
        {
            // ReSharper disable once SuspiciousTypeConversion.Global
            if (entity is ITenantEntity tenantEntity)
                tenantEntity.TenantId = TenantProvider?.TenantId ?? throw new MissingImplementationException(nameof(ITenantProvider));

            // ReSharper disable once SuspiciousTypeConversion.Global
            if (entity is IUnitEntity unitEntity)
                unitEntity.UnitId = UnitProvider?.UnitId ?? throw new MissingImplementationException(nameof(IUnitProvider));

            // ReSharper disable once SuspiciousTypeConversion.Global
            if (entity is IDepartmentEntity departmentEntity)
                departmentEntity.DepartmentId = DepartmentProvider?.DepartmentId ??
                                                throw new MissingImplementationException(nameof(IDepartmentProvider));
        }

        DbContext.Set<TEntity>().AddRange(entities);
    }

    public void SoftRemove<TSoftDeleteEntity>(TSoftDeleteEntity entity) where TSoftDeleteEntity : class, TEntity, ISoftDelete
    {
        entity.DeletedAt = TimeProvider.GetLocalNow();

        if (DbContext.Entry(entity).State == EntityState.Detached)
            DbContext.Set<TSoftDeleteEntity>().Update(entity);
    }

    public void SoftRemoveRange<TSoftDeleteEntity>(IReadOnlyList<TSoftDeleteEntity> entities) where TSoftDeleteEntity : class, TEntity, ISoftDelete
    {
        if (entities.Count == 0) return;

        var detachedEntities = new List<TSoftDeleteEntity>();

        foreach (var entity in entities)
        {
            entity.DeletedAt = TimeProvider.GetLocalNow();

            if (DbContext.Entry(entity).State == EntityState.Detached)
                detachedEntities.Add(entity);
        }

        if (detachedEntities.Count > 0)
            DbContext.Set<TSoftDeleteEntity>().UpdateRange(detachedEntities);
    }

    public void Remove(TEntity entity) =>  DbContext.Set<TEntity>().Remove(entity);

    public void RemoveRange(IReadOnlyList<TEntity> entities) => DbContext.Set<TEntity>().RemoveRange(entities);
}
