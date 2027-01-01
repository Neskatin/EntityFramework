using Microsoft.EntityFrameworkCore;
using SecureHive.EntityFramework.Abstractions;

namespace SecureHive.EntityFramework.PostgreSQL;

public static class ModelBuilderExtensions
{
    public static ModelBuilder AddRowVersion(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (entityType.ClrType != typeof(IRowVersion<uint>) && !entityType.ClrType.IsAssignableTo(typeof(IRowVersion<uint>)))
                continue;

            modelBuilder.Entity(entityType.ClrType)
                .Property(nameof(IRowVersion<uint>.RowVersion))
                .IsRowVersion()
                .IsConcurrencyToken()
                .HasColumnName("xmin");
        }

        return modelBuilder;
    }
}
