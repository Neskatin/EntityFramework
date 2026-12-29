using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SecureHive.EntityFramework.Extensions;

public static class ModelBuilderExtensions
{
    private static readonly ValueConverter _dateTimeConverter =
        new ValueConverter<DateTime, DateTime>(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

    private static readonly ValueConverter _emptyToNullConverter =
        new ValueConverter<string, string>(s => (s == string.Empty ? null : s)!, s => s);

    public static ModelBuilder UseDateTimeKindUtc(this ModelBuilder modelBuilder)
    {
        modelBuilder.UseConverterForProperties(
            x => x.ClrType == typeof(DateTime) || x.ClrType == typeof(DateTime?),
            _dateTimeConverter
        );

        return modelBuilder;
    }

    public static ModelBuilder UseStringEmptyToNullConverter(this ModelBuilder modelBuilder)
    {
        modelBuilder.UseConverterForProperties(
            x => x.ClrType == typeof(string) && x.IsNullable,
            _emptyToNullConverter
        );

        return modelBuilder;
    }

    public static ModelBuilder UseConverterForProperties(
        this ModelBuilder modelBuilder,
        Func<IMutableProperty, bool> condition,
        ValueConverter converter
    )
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            foreach (var property in entityType.GetProperties())
                if (condition(property))
                    property.SetValueConverter(converter);

        return modelBuilder;
    }

    public static ModelBuilder SetQueryFilter<TEntity>(this ModelBuilder modelBuilder, string name, Expression<Func<TEntity, bool>> expression)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!entityType.ClrType.IsAssignableTo(typeof(TEntity)))
                continue;

            // Derived entities inherit the filter from their base entity; EF Core only allows filters on the root
            if (entityType.BaseType?.ClrType.IsAssignableTo(typeof(TEntity)) == true)
                continue;

            // EF Core requires the filter parameter to be the exact entity type, not an interface or base class
            var parameter = Expression.Parameter(entityType.ClrType, expression.Parameters[0].Name);
            var body = ReplacingExpressionVisitor.Replace(expression.Parameters[0], parameter, expression.Body);

            entityType.SetQueryFilter(name, Expression.Lambda(body, parameter));
        }

        return modelBuilder;
    }
}
