using System;
using System.Threading;
using System.Threading.Tasks;

namespace Tonga.Scalar;

/// <summary>
/// Result of a task that starts each time the value is awaited.
/// </summary>
public sealed class TaskAsAsyncScalar<T>(Func<CancellationToken, Task<T>> origin) : AsyncScalarEnvelope<T>(
    async cancellation => await origin(cancellation)
)
{
    /// <summary>
    /// Result of a task that starts each time the value is awaited.
    /// </summary>
    public TaskAsAsyncScalar(Func<Task<T>> origin) : this(_ => origin())
    { }
}
