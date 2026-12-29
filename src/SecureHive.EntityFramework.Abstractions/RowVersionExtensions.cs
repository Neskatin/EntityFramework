namespace SecureHive.EntityFramework.Abstractions;

public static class RowVersionExtensions
{
    public static bool IsRowVersionEquals(this IRowVersion<byte[]> a, IRowVersion<byte[]> b) =>
        IsRowVersionEquals(a.RowVersion, b.RowVersion);

    public static bool IsRowVersionEquals(this IRowVersion<byte[]> a, byte[] b) => IsRowVersionEquals(a.RowVersion, b);

    public static bool IsRowVersionEquals(byte[] a, byte[] b) => a.SequenceEqual(b);

    public static string ToToken(this IRowVersion<byte[]> rowVersion) => ToToken(rowVersion.RowVersion);

    public static string ToToken(byte[] token) => Convert.ToBase64String(token);

    public static byte[] FromToken(string token) => Convert.FromBase64String(token);

    public static bool IsRowVersionEquals(this IRowVersion<uint> a, IRowVersion<uint> b) => IsRowVersionEquals(a.RowVersion, b.RowVersion);

    public static bool IsRowVersionEquals(this IRowVersion<uint> a, uint b) => IsRowVersionEquals(a.RowVersion, b);

    public static bool IsRowVersionEquals(uint a, uint b) => a == b;
}
