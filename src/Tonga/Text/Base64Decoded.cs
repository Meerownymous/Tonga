

using System;
using Tonga.Bytes;

namespace Tonga.Text
{
    /// <summary>
    /// An <see cref="IText"/> decoded from a Base64 <see cref="IText"/>.
    /// </summary>
    public sealed class Base64Decoded : TextEnvelope
    {
        /// <summary>
        /// A Base64 <see cref="string"/> as a decoded <see cref="IText"/>.
        /// </summary>
        /// <param name="str">string to decode</param>
        public Base64Decoded(String str) : this(str.AsText())
        { }

        /// <summary>
        /// An <see cref="IText"/> decoded from a Base64 <see cref="IText"/>.
        /// </summary>
        /// <param name="text">text to decode</param>
        public Base64Decoded(IText text) : base(
            new Bytes.Base64Decoded(
                new AsBytes(text)
            ).AsText()
        )
        { }
    }

    public static partial class TextSmarts
    {

    /// <summary>
    /// A Base64 <see cref="string"/> as a decoded <see cref="IText"/>.
        /// </summary>
        /// <param name="str">string to decode</param>
        public static Base64Decoded AsBase64Decoded(this String str) => new(str.AsText());

        /// <summary>
        /// An <see cref="IText"/> decoded from a Base64 <see cref="IText"/>.
        /// </summary>
        /// <param name="text">text to decode</param>
        public static Base64Decoded AsBase64Decoded(this IText text) => new(text);
    }
}
