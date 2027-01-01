using System.IO.Compression;

namespace SecureHive.EntityFramework.Utils;

public static class BrotliCompression
{
    public static byte[] Compress(byte[] bytes)
    {
        using var output = new MemoryStream();
        using (var brotli = new BrotliStream(output, CompressionLevel.Optimal))
        {
            brotli.Write(bytes, 0, bytes.Length);
            brotli.Flush();
        }

        return output.ToArray();
    }

    public static byte[] Decompress(byte[] compressedData)
    {
        using var input = new MemoryStream(compressedData);
        using var brotli = new BrotliStream(input, CompressionMode.Decompress);

        using var output = new MemoryStream();
        brotli.CopyTo(output);

        return output.ToArray();
    }
}
