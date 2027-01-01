namespace SecureHive.EntityFramework.Abstractions;

public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
{
    void Apply(TEvent @event);
}
