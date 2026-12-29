namespace SecureHive.EntityFramework.Utils;

public static class PropertyUtils
{
    public static bool IsDefaultValue(object value, Type type)
    {
        if (!type.IsValueType)
            return false;

        var defaultValue = Activator.CreateInstance(type);

        return Equals(value, defaultValue);
    }

    public static object? NormalizeValue(object? value) =>
        value switch
        {
            string str => string.IsNullOrWhiteSpace(str) ? null : str,
            Enum enumValue => enumValue.ToString(),
            _ => value,
        };

    public static bool HasPropertyChanged(object? originalValue, object? currentValue)
    {
        var type = originalValue?.GetType() ?? currentValue?.GetType();

        if (type is null)
            return false;

        if (type == typeof(string))
        {
            return !string.Equals(
                NormalizeValue(originalValue) as string,
                NormalizeValue(currentValue) as string,
                StringComparison.Ordinal
            );
        }

        if (originalValue is not null && IsDefaultValue(originalValue, type))
            originalValue = null;

        if (currentValue is not null && IsDefaultValue(currentValue, type))
            currentValue = null;

        return !Equals(originalValue, currentValue);
    }
}
