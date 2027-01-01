

using System;

namespace Tonga.Text
{
    /// <summary>
    /// An empty text.
    /// </summary>
    public sealed class Empty() : IText
    {
        public string Str() => String.Empty;
    }
}
