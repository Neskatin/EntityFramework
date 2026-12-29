using SecureHive.ErrorOr;

namespace SecureHive.EntityFramework.Abstractions;

public interface IUnitOfWork : IAsyncDisposable
{
    ITransactionManager Transaction { get; }

    ISessionProvider Session { get; }

    TCache GetCache<TCache>(params string[] ignoredQueryFilters) where TCache : class, ICache;

    TStore GetStore<TStore>(params string[] ignoredQueryFilters) where TStore : class, IStore;

    TQuery GetQuery<TQuery>(params string[] ignoredQueryFilters) where TQuery : class, IQuery;

    Task<ErrorOr<Success>> SaveChangesAsync(CancellationToken cancellationToken = default);
}
