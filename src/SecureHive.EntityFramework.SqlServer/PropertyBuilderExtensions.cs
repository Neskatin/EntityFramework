using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SecureHive.EntityFramework.Extensions;
using SecureHive.EntityFramework.Utils;

namespace SecureHive.EntityFramework.SqlServer;

public static class PropertyBuilderExtensions
{
    public static PropertyBuilder<TEnum> HasEnumConversion<TEnum>(this PropertyBuilder<TEnum> propertyBuilder)
            where TEnum : Enum
    {
        propertyBuilder.HasConversion<byte>().HasColumnType("tinyint");

        return propertyBuilder;
    }


    public static PropertyBuilder<TEnum?> HasNullableEnumConversion<TEnum>(this PropertyBuilder<TEnum?> propertyBuilder)
        where TEnum : struct, Enum
    {
        propertyBuilder.HasConversion<byte?>().HasColumnType("tinyint");

        return propertyBuilder;
    }

    public static PropertyBuilder<TEnum> HasStringEnumConversion<TEnum>(this PropertyBuilder<TEnum> propertyBuilder, int maxLength = 20)
        where TEnum : Enum
    {
        propertyBuilder.HasConversion<string>().HasMaxLength(maxLength);

        return propertyBuilder;
    }

    public static PropertyBuilder<TEnum?> HasNullableStringEnumConversion<TEnum>(
        this PropertyBuilder<TEnum?> propertyBuilder,
        int maxLength = 20
    )
        where TEnum : struct, Enum
    {
        propertyBuilder.HasConversion<string>().HasMaxLength(maxLength);

        return propertyBuilder;
    }

    public static PropertyBuilder<TEntity> HasJsonConversion<TEntity>(
        this PropertyBuilder<TEntity> propertyBuilder,
        JsonSerializerContext context,
        bool useDefault = true
    )
        where TEntity : class
    {
        var converter = new ValueConverter<TEntity, string>(
            v => JsonSerializer.Serialize(v, typeof(TEntity), context),
            v => JsonSerializer.Deserialize(v, typeof(TEntity), context) as TEntity ?? null!
        );

        propertyBuilder.HasConversion(converter);
        propertyBuilder.Metadata.SetValueConverter(converter);
        propertyBuilder.Metadata.SetValueComparer(GetJsonValueComparer<TEntity>(context));
        propertyBuilder.HasColumnType("nvarchar(max)");

        if (useDefault)
            propertyBuilder.HasDefaultValueSql(GetDefaultJsonSql<TEntity>());

        return propertyBuilder;
    }

    public static PropertyBuilder<TEntity?> HasNullableJsonConversion<TEntity>(
        this PropertyBuilder<TEntity?> propertyBuilder,
        JsonSerializerContext context
    )
        where TEntity : class
    {
        var converter = new ValueConverter<TEntity?, string?>(
            v => v == null ? null : JsonSerializer.Serialize(v, typeof(TEntity), context),
            v => v == null ? null : JsonSerializer.Deserialize(v, typeof(TEntity), context) as TEntity
        );

        propertyBuilder.HasConversion(converter);
        propertyBuilder.Metadata.SetValueConverter(converter);
        propertyBuilder.Metadata.SetValueComparer(GetNullableJsonValueComparer<TEntity>(context));
        propertyBuilder.HasColumnType("nvarchar(max)");

        return propertyBuilder;
    }


    public static PropertyBuilder<TEntity> HasGzipJsonConversion<TEntity>(
        this PropertyBuilder<TEntity> propertyBuilder,
        JsonSerializerContext context,
        bool useDefault = true
    )
        where TEntity : class
    {
        var converter = new ValueConverter<TEntity, byte[]>(
            v => GZipCompression.Compress(JsonSerializer.SerializeToUtf8Bytes(v, typeof(TEntity), context)),
            v => JsonSerializer.Deserialize(GZipCompression.Decompress(v), typeof(TEntity), context) as TEntity ?? null!
        );

        propertyBuilder.HasConversion(converter);
        propertyBuilder.Metadata.SetValueConverter(converter);
        propertyBuilder.Metadata.SetValueComparer(GetJsonValueComparer<TEntity>(context));
        propertyBuilder.HasColumnType("varbinary(max)");

        if (useDefault)
            propertyBuilder.HasDefaultValueSql(GetDefaultCompressedJsonSql<TEntity>());

        return propertyBuilder;
    }

    public static PropertyBuilder<TEntity?> HasNullableGzipJsonConversion<TEntity>(
        this PropertyBuilder<TEntity?> propertyBuilder,
        JsonSerializerContext context
    )
        where TEntity : class
    {
        var converter = new ValueConverter<TEntity?, byte[]?>(
            v => v == null ? null : GZipCompression.Compress(JsonSerializer.SerializeToUtf8Bytes(v, typeof(TEntity), context)),
            v => v == null ? null : JsonSerializer.Deserialize(GZipCompression.Decompress(v), typeof(TEntity), context) as TEntity
        );

        propertyBuilder.HasConversion(converter);
        propertyBuilder.Metadata.SetValueConverter(converter);
        propertyBuilder.Metadata.SetValueComparer(GetNullableJsonValueComparer<TEntity>(context));
        propertyBuilder.HasColumnType("varbinary(max)");

        return propertyBuilder;
    }

    public static PropertyBuilder<TEntity> HasBrotliJsonConversion<TEntity>(
        this PropertyBuilder<TEntity> propertyBuilder,
        JsonSerializerContext context,
        bool useDefault = true
    )
        where TEntity : class
    {
        var converter = new ValueConverter<TEntity, byte[]>(
            v => BrotliCompression.Compress(JsonSerializer.SerializeToUtf8Bytes(v, typeof(TEntity), context)),
            v => JsonSerializer.Deserialize(BrotliCompression.Decompress(v), typeof(TEntity), context) as TEntity ?? null!
        );

        propertyBuilder.HasConversion(converter);
        propertyBuilder.Metadata.SetValueConverter(converter);
        propertyBuilder.Metadata.SetValueComparer(GetJsonValueComparer<TEntity>(context));
        propertyBuilder.HasColumnType("varbinary(max)");

        if (useDefault)
            propertyBuilder.HasDefaultValueSql(GetDefaultCompressedJsonSql<TEntity>());

        return propertyBuilder;
    }

    public static PropertyBuilder<TEntity?> HasNullableBrotliJsonConversion<TEntity>(
        this PropertyBuilder<TEntity?> propertyBuilder,
        JsonSerializerContext context
    )
        where TEntity : class
    {
        var converter = new ValueConverter<TEntity?, byte[]?>(
            v => v == null ? null : BrotliCompression.Compress(JsonSerializer.SerializeToUtf8Bytes(v, typeof(TEntity), context)),
            v => v == null ? null : JsonSerializer.Deserialize(BrotliCompression.Decompress(v), typeof(TEntity), context) as TEntity
        );

        propertyBuilder.HasConversion(converter);
        propertyBuilder.Metadata.SetValueConverter(converter);
        propertyBuilder.Metadata.SetValueComparer(GetNullableJsonValueComparer<TEntity>(context));
        propertyBuilder.HasColumnType("varbinary(max)");

        return propertyBuilder;
    }

    private static ValueComparer<TEntity> GetJsonValueComparer<TEntity>(JsonSerializerContext context) where TEntity : class =>
        new(
            (l, r) => JsonSerializer.Serialize(l, typeof(TEntity), context) == JsonSerializer.Serialize(r, typeof(TEntity), context),
            v => JsonSerializer.Serialize(v, typeof(TEntity), context).GetHashCode(),
            v => JsonSerializer.Deserialize(JsonSerializer.Serialize(v, typeof(TEntity), context), typeof(TEntity), context) as TEntity ??
                 null!
        );

    private static ValueComparer<TEntity?> GetNullableJsonValueComparer<TEntity>(JsonSerializerContext context) where TEntity : class =>
        new(
            (l, r) => (l == null && r == null) ||
                      JsonSerializer.Serialize(l, typeof(TEntity), context) == JsonSerializer.Serialize(r, typeof(TEntity), context),
            v => JsonSerializer.Serialize(v, typeof(TEntity), context).GetHashCode(),
            v => v == null
                ? null
                : JsonSerializer.Deserialize(JsonSerializer.Serialize(v, typeof(TEntity), context), typeof(TEntity), context) as TEntity
        );

    private static string GetDefaultJsonSql<TEntity>() where TEntity : class => typeof(TEntity).IsCollection() ? "'[]'" : "'{}'";

    private static string GetDefaultCompressedJsonSql<TEntity>() where TEntity : class => $"COMPRESS('{GetDefaultJsonSql<TEntity>()}')";
}
