namespace Orbit.Helpers;

// SPT's zlib, which moved to another namespace in 5.0.
internal static class Zip
{
#if SPT5
    internal static byte[] Compress(byte[] data) => SPTushonka.Common.Http.Zlib.Compress(data);
    internal static bool IsCompressed(byte[] data) => SPTushonka.Common.Http.Zlib.IsCompressed(data);
    internal static byte[] Decompress(byte[] data) => SPTushonka.Common.Http.Zlib.Decompress(data);
#else
    internal static byte[] Compress(byte[] data) => SPT.Common.Utils.Zlib.Compress(data, SPT.Common.Utils.ZlibCompression.Maximum);
    internal static bool IsCompressed(byte[] data) => SPT.Common.Utils.Zlib.IsCompressed(data);
    internal static byte[] Decompress(byte[] data) => SPT.Common.Utils.Zlib.Decompress(data);
#endif
}
