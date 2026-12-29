using SecureHive.EntityFramework.Models;

namespace SecureHive.EntityFramework.Contracts;

public interface IViewMaterializer<in TEntity> : IAddedViewMaterializer<TEntity>, IModifiedViewMaterializer<TEntity>, IDeletedViewMaterializer<TEntity>;

public interface IAddedViewMaterializer<in TEntity>
{
    static abstract ValueTask EntityAddedAsync(IServiceProvider serviceProvider, TEntity entity, CancellationToken cancellationToken);
}

public interface IModifiedViewMaterializer<in TEntity>
{
    static abstract ValueTask EntityModifiedAsync(IServiceProvider serviceProvider, TEntity entity, IReadOnlyList<PropertyChange> changes, CancellationToken cancellationToken);
}

public interface IDeletedViewMaterializer<in TEntity>
{
    static abstract ValueTask EntityDeletedAsync(IServiceProvider serviceProvider, TEntity entity, CancellationToken cancellationToken);
}
