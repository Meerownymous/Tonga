using System.Threading;
using System.Threading.Tasks;

namespace Tonga;

/// <summary>
/// A capsule for anything that is produced asynchronously. Building the capsule costs nothing. The work starts when you
/// await the value.
/// </summary>
public interface IAsyncScalar<TValue>
{
    /// <summary>
    /// Access the value.
    /// </summary>
    ValueTask<TValue> Value(CancellationToken cancellation = default);
}
