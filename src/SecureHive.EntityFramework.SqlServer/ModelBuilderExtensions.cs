using Microsoft.EntityFrameworkCore;
using SecureHive.EntityFramework.Abstractions;

namespace SecureHive.EntityFramework.SqlServer;

public static class ModelBuilderExtensions
{
    public static ModelBuilder AddRowVersion(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (entityType.ClrType != typeof(IRowVersion<byte[]>) && !entityType.ClrType.IsAssignableTo(typeof(IRowVersion<byte[]>)))
                continue;

            modelBuilder.Entity(entityType.ClrType)
                .Property(nameof(IRowVersion<byte[]>.RowVersion))
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnType("rowversion");
        }

        return modelBuilder;
    }
}
