namespace SecureHive.EntityFramework.Extensions;

public static class TypeExtensions
{
    public static bool IsCollection(this Type type) =>
        type.IsArray ||
        (type.IsGenericType &&
         !type.IsDictionary() &&
         (
             type.GetGenericTypeDefinition() == typeof(List<>) ||
             type.GetGenericTypeDefinition() == typeof(IList<>) ||
             type.GetGenericTypeDefinition() == typeof(ICollection<>) ||
             type.GetGenericTypeDefinition() == typeof(IEnumerable<>)
         )) ||
        (!type.IsDictionary() &&
         type.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>)));

    public static bool IsDictionary(this Type type) =>
        (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Dictionary<,>)) ||
        type.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IDictionary<,>));
}
