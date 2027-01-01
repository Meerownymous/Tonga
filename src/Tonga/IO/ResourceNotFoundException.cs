

using System;
using System.Reflection;
using Tonga.Text;

namespace Tonga.IO.Error
{
    /// <summary>
    /// Exception for a resource that cannot be found.
    /// </summary>
    public class ResourceNotFoundException : Exception
    {
        /// <summary>
        /// Tells which resource was searched for and which ones are available.
        /// </summary>
        /// <param name="missing">the missing one</param>
        /// <param name="container">the searched container</param>
        public ResourceNotFoundException(string missing, Assembly container) : base(
            new Formatted(
                "Resource '{0}' not found.\r\n{1} resources are available\r\n{2}",
                missing,
                container.GetManifestResourceNames().Length.ToString(),
                container
                    .GetManifestResourceNames()
                    .AsJoined("\r\n")
                    .Str()
            ).Str()
        )
        { }
    }
}
