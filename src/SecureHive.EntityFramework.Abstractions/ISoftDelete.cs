namespace SecureHive.EntityFramework.Abstractions;

public interface ISoftDelete
{
    public DateTimeOffset? DeletedAt { get; set; }
}
