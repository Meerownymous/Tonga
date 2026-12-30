

using System;
using Tonga.Scalar;

namespace Tonga.Bytes
{
    /// <summary>
    /// Bytes that are read once and then remembered.
    /// </summary>
    public sealed class Sticky : IBytes
    {
        private readonly Lazy<byte[]> bytes;

        /// <summary>
        /// Bytes that are read once and then remembered.
        /// </summary>
        /// <param name="input">The input</param>
        public Sticky(Func<IConduit> input) : this(() => new AsBytes(input()))
        { }

        /// <summary>
        /// Bytes that are read once and then remembered.
        /// </summary>
        /// <param name="bytes"></param>
        public Sticky(IScalar<IBytes> bytes) : this(bytes.Value)
        { }

        public Sticky(Func<IBytes> bytes)
        {
            this.bytes = new Lazy<byte[]>(() => bytes().Raw());
        }

        public byte[] Raw()
        {
            return this.bytes.Value;
        }
    }
}
