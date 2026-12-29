using SecureHive.ErrorOr;

namespace SecureHive.EntityFramework.Abstractions;

public interface ITransactionManagerEventHandler
{
    ValueTask<ErrorOr<Success>> OnTransactionBeginAsync(CancellationToken cancellationToken = default);
    ValueTask<ErrorOr<Success>> OnSavePointCreatedAsync(string name, CancellationToken cancellationToken = default);
    ValueTask<ErrorOr<Success>> OnSavePointReleaseAsync(string name, CancellationToken cancellationToken = default);
    ValueTask<ErrorOr<Success>> OnTransactionCommitAsync(CancellationToken cancellationToken = default);
    ValueTask<ErrorOr<Success>> OnTransactionRollbackAsync(CancellationToken cancellationToken = default);
}

public abstract class TransactionManagerEventHandler : ITransactionManagerEventHandler
{
    public virtual ValueTask<ErrorOr<Success>> OnTransactionBeginAsync(CancellationToken cancellationToken = default) => ValueTask.FromResult<ErrorOr<Success>>(Result.Success);

    public virtual ValueTask<ErrorOr<Success>> OnSavePointCreatedAsync(string name, CancellationToken cancellationToken = default) => ValueTask.FromResult<ErrorOr<Success>>(Result.Success);

    public virtual ValueTask<ErrorOr<Success>> OnSavePointReleaseAsync(string name, CancellationToken cancellationToken = default) => ValueTask.FromResult<ErrorOr<Success>>(Result.Success);

    public virtual ValueTask<ErrorOr<Success>> OnTransactionCommitAsync(CancellationToken cancellationToken = default) => ValueTask.FromResult<ErrorOr<Success>>(Result.Success);

    public virtual ValueTask<ErrorOr<Success>> OnTransactionRollbackAsync(CancellationToken cancellationToken = default) => ValueTask.FromResult<ErrorOr<Success>>(Result.Success);
}
