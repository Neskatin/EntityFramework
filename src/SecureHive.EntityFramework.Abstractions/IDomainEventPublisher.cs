namespace SecureHive.EntityFramework.Abstractions;

public interface IDomainEventPublisher<in TIdentifier>
{
    Task PublishAsync(IReadOnlyList<IDomainEvent<TIdentifier>> events, CancellationToken cancellationToken = default);
}

