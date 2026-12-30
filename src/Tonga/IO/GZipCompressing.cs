using System.IO;
using System.IO.Compression;
using Tonga.Scalar;

namespace Tonga.IO
{
    /// <summary>
    /// A conduit that compresses.
    /// </summary>
    public sealed class GZipCompressing(IConduit output, CompressionLevel level = CompressionLevel.Optimal) : IConduit
    {
        /// <summary>
        /// A stream that is set up for compressing.
        /// </summary>
        public Stream Stream() => new GZipStream(output.Stream(), level, true);
    }
}
