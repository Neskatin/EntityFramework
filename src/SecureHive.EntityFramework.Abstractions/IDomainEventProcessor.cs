namespace SecureHive.EntityFramework.Abstractions;

public interface IDomainEventProcessor<in TEvent> where TEvent : IDomainEvent
{
    Task HandleAsync(TEvent @event);
}
