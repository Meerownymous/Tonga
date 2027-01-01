

using System;
using System.IO;
using Tonga.Scalar;

namespace Tonga.IO
{
    /// <summary>
    /// Temporary file. It is deleted when the object is disposed.
    /// </summary>
    public sealed class TempFile(Func<string> path) : IScalar<String>, IDisposable
    {
        private readonly Lazy<string> path = new(path);

        /// <summary>
        /// Temporary file with the given extension. It is deleted when the object is disposed.
        /// </summary>
        /// <param name="extension">The file extension for the temprary file</param>
        public TempFile(string extension) : this(() =>
            {
                var file = Path.GetTempFileName();
                extension = extension.TrimStart('.');
                var renamed = $"{file.Substring(0, file.LastIndexOf('.'))}.{extension}";
                File.Move(file, renamed);
                return renamed;
            }
        )
        { }

        /// <summary>
        /// The temporary file is deleted when the object is disposed.
        /// </summary>
        /// <param name="file">The file</param>
        public TempFile(FileInfo file) : this(() => file.FullName)
        { }

        /// <summary>
        /// Ctor
        /// </summary>
        public TempFile() : this(Path.GetTempFileName)
        { }

        /// <summary>
        /// Path of the temporary file. The first call creates the file.
        /// </summary>
        public string Value() => path.Value;

        /// <summary>
        /// Deletes the temporary file.
        /// </summary>
        public void Dispose() => File.Delete(path.Value);
    }
}
