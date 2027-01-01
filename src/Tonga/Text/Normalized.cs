

using System;
using System.Text.RegularExpressions;

namespace Tonga.Text;

/// <summary>
/// A normalized <see cref="IText"/>. Each run of whitespace becomes a single space.
/// </summary>
public sealed class Normalized(IText text) : TextEnvelope(
    () => Regex.Replace(new Trimmed(text).Str(), "\\s+", " ")
)
{
    /// <summary>
    /// A normalized <see cref="IText"/>. Each run of whitespace becomes a single space.
    /// </summary>
    /// <param name="text">text to normalize</param>
    public Normalized(String text) : this(text.AsText())
    { }
}
