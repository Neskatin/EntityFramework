namespace SecureHive.EntityFramework.Abstractions;

public interface IEntity<out TIdentifier> where TIdentifier : struct, IEquatable<TIdentifier>
{
    TIdentifier Id { get; }
}

