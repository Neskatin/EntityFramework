namespace SecureHive.EntityFramework.Abstractions;

public interface IAggregateRoot<out TIdentifier> : IEntity<TIdentifier>  where TIdentifier : struct, IEquatable<TIdentifier>
{
    IReadOnlyList<IDomainEvent<TIdentifier>> GetUncommittedEvents();

    void ClearUncommittedEvents();
}

