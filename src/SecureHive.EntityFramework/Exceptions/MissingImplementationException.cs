namespace SecureHive.EntityFramework.Exceptions;

public sealed class MissingImplementationException(string name) : Exception($"Implementation for interface {name} is missing.");
