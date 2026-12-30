

using System;

namespace Tonga.Text;

/// <summary>
/// An <see cref="IText"/> in which one text is replaced by another.
/// </summary>
public sealed class Replaced(IText text, String find, String replace) : TextEnvelope(
    () => text.Str().Replace(find, replace)
);

public static partial class TextSmarts
{
    /// <summary>
    /// An <see cref="IText"/> in which one text is replaced by another.
    /// </summary>
    public static IText AsReplaced(this IText text, String find, String replace) =>
        new Replaced(text, find, replace);
}

