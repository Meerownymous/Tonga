

using System;
using System.IO;
using Tonga.IO;
using Tonga.Scalar;

namespace Tonga.Bytes
{
    /// <summary>
    /// Input as bytes. Disposes the input.
    /// </summary>
    public sealed class ConduitAsBytes : IBytes
    {
        private readonly Func<byte[]> bytes;

        /// <summary>
        /// Input as bytes.
        /// </summary>
        public ConduitAsBytes(IConduit src, int max = 16 << 10)
        {
            this.bytes = () =>
            {
                var baos = new MemoryStream();

                using var source = src.Stream();
                using var stream = new TeeOnRead(new AsConduit(source), new AsConduit(baos)).Stream();
                byte[] readBuffer = new byte[max];
                while (stream.Read(readBuffer, 0, readBuffer.Length) > 0)
                { }
                var output = baos.ToArray();
                return output;
            };
        }

        /// <summary>
        /// Get the content as a byte array. Disposes the input.
        /// </summary>
        /// <returns>content as byte array</returns>
        public byte[] Raw()=> this.bytes();
    }
}
