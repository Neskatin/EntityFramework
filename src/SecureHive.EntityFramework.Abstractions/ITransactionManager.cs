namespace SecureHive.EntityFramework.Abstractions;

public interface ITransactionManager : IAsyncDisposable
{
    Task<ITransactionScope> BeginAsync(CancellationToken cancellationToken = default);
}

