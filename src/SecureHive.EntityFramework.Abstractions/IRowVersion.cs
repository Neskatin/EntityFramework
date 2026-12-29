namespace SecureHive.EntityFramework.Abstractions;

public interface IRowVersion<TRowVersion>
{
    TRowVersion RowVersion { get; set; }
}
