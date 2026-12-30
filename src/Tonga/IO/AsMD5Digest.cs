

using System.Security.Cryptography;

namespace Tonga.IO;

/// <summary>
/// MD5 checksum of an input.
/// </summary>
public sealed class AsMD5Digest(IConduit source) : DigestEnvelope(source, MD5.Create);
