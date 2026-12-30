

using System;
using System.IO;

namespace Tonga.IO;

/// <summary>
/// Input that is copied to memory and then read from there.
/// </summary>
public sealed class MemoryCopy(Func<Stream> origin) : IConduit
{
    /// <summary>
    /// Input that is copied to memory and then read from there.
    /// </summary>
    public MemoryCopy(Stream origin) : this(() => origin)
    { }

    /// <summary>
    /// Input that is copied to memory and then read from there.
    /// </summary>
    public MemoryCopy(IConduit origin) : this(origin.Stream)
    { }

    private readonly Lazy<MemoryStream> memory = new(() =>
        {
            var memStream = new MemoryStream();
            origin().CopyTo(memStream);
            memStream.Seek(0, SeekOrigin.Begin);
            return memStream;
        }
    );

    public Stream Stream() => memory.Value;
}
