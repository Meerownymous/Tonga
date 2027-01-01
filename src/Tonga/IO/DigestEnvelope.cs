

using System.Security.Cryptography;

namespace Tonga.IO
{
    /// <summary>
    /// Envelope for digests.
    /// </summary>
    public abstract class DigestEnvelope(IConduit source, System.Func<HashAlgorithm> algorithmFactory) : IBytes
    {
        /// <summary>
        /// Digest
        /// </summary>
        public byte[] Raw()
        {
            using var sha = algorithmFactory();
            return sha.ComputeHash(source.Stream());
        }
    }
}
