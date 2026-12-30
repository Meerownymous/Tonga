

using System;
using Tonga.Scalar;

namespace Tonga.Text
{
    /// <summary>
    /// An envelope for <see cref="IText"/>.
    /// </summary>
    public abstract class TextEnvelope(Func<string> origin) : IText
    {
        /// <summary>
        /// An envelope for <see cref="IText"/>.
        /// </summary>
        /// <param name="origin">How to create the value</param>
        public TextEnvelope(IText origin) : this(origin.Str)
        { }

        /// <summary>
        /// Get the text as a string.
        /// </summary>
        /// <returns></returns>
        public String Str() => origin();
    }
}
