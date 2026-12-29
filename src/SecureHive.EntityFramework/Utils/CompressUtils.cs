using System.IO.Compression;

namespace SecureHive.EntityFramework.Utils;

public static class CompressUtils
{
    public static byte[] GZipCompressBytes(byte[] bytes)
    {
        using var output = new MemoryStream();
        using (var gzip = new GZipStream(output, CompressionMode.Compress))
        {
            gzip.Write(bytes, 0, bytes.Length);
            gzip.Flush();
        }

        var result = output.ToArray();
        result[9] = 255; // unify OS byte in gzip header (os header: Linux=3, Windows=10, macOS=19, Unknown=255)

        return result;
    }

    public static byte[] GZipDecompressBytes(byte[] compressedData)
    {
        using var input = new MemoryStream(compressedData);
        using var gzip = new GZipStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        gzip.CopyTo(output);

        return output.ToArray();
    }
}
