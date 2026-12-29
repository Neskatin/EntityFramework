using SecureHive.ErrorOr;

namespace SecureHive.EntityFramework.Abstractions;

public interface ITransactionScope : IAsyncDisposable
{
    Task<ErrorOr<Success>> CommitAsync(CancellationToken cancellationToken = default);
    Task<ErrorOr<Success>> RollbackAsync(CancellationToken cancellationToken = default);
}
