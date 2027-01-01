namespace SecureHive.EntityFramework.Abstractions;

public interface IDomainEvent;

public interface IDomainEvent<out TIdentifier> : IDomainEvent
{
    TIdentifier EventId { get; }
}

public interface IDomainEvent<out TEventIdentifier, out TAggregateId> : IDomainEvent<TEventIdentifier>
{
    TAggregateId AggregateId { get; }

    long AggregateVersion { get; }
}
