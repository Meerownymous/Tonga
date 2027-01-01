using System;
using System.Threading;
using System.Threading.Tasks;

namespace Tonga.Optional;

/// <summary>
/// Async optional that acts when it has no value.
/// </summary>
public sealed class IfNot<TValue>(
    IAsyncOptional<TValue> origin,
    Func<CancellationToken, ValueTask> then
) : AsyncOptEnvelope<TValue>(origin.IfNot(then))
{
    /// <summary>
    /// Async optional that awaits an act without cancellation.
    /// </summary>
    public IfNot(IAsyncOptional<TValue> origin, Func<ValueTask> then) : this(
        origin, _ => then()
    )
    { }

    /// <summary>
    /// Async optional that acts without a wait.
    /// </summary>
    public IfNot(IAsyncOptional<TValue> origin, Action then) : this(
        origin,
        _ =>
        {
            then();
            return default;
        }
    )
    { }
}
