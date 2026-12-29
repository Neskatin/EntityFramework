namespace SecureHive.EntityFramework.Models;

public sealed class PropertyChange
{
    public required string PropertyName { get; init; }
    public required Type PropertyType { get; init; }
    public required object? OldValue { get; init; }
    public required object? NewValue { get; init; }
}
