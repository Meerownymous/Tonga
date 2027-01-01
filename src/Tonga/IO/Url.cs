

using System;

namespace Tonga.IO
{
    /// <summary>
    /// Web <see cref="Uri"/> from a <see cref="string"/>. Checks the format.
    /// </summary>
    public sealed class Url(string src) : IScalar<Uri>
    {
        /// <summary>
        /// Get the Uri.
        /// </summary>
        /// <returns></returns>
        public Uri Value()
        {
            if (!src.StartsWith("http://") && !src.StartsWith("https://") && !src.StartsWith("ftp://"))
            {
                throw new ArgumentException("url must start with http or https");
            }
            return new Uri(src);
        }
    }
}
