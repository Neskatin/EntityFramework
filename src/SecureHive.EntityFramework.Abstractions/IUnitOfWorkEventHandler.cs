using SecureHive.ErrorOr;

namespace SecureHive.EntityFramework.Abstractions;

public interface IUnitOfWorkEventHandler
{
    ValueTask<ErrorOr<Success>> OnPreSaveChangesAsync(CancellationToken cancellationToken = default);
    ValueTask<ErrorOr<Success>> OnPostSaveChangesAsync(CancellationToken cancellationToken = default);
}

public abstract class UnitOfWorkEventHandler : IUnitOfWorkEventHandler
{
    public virtual ValueTask<ErrorOr<Success>> OnPreSaveChangesAsync(CancellationToken cancellationToken = default) => ValueTask.FromResult<ErrorOr<Success>>(Result.Success);

    public virtual ValueTask<ErrorOr<Success>> OnPostSaveChangesAsync(CancellationToken cancellationToken = default) => ValueTask.FromResult<ErrorOr<Success>>(Result.Success);
}
