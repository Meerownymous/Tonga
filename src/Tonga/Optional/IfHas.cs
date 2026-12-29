using System;
using System.Threading;
using System.Threading.Tasks;

namespace Tonga.Optional;

/// <summary>
/// Async optional that acts on its value when it is there.
/// </summary>
public sealed class IfHas<TValue>(
    IAsyncOptional<TValue> origin,
    Func<TValue, CancellationToken, ValueTask> then
) : AsyncOptEnvelope<TValue>(origin.IfHas(then))
{
    /// <summary>
    /// Async optional that acts on its value when it is there.
    /// </summary>
    public IfHas(IAsyncOptional<TValue> origin, Func<TValue, ValueTask> then) : this(
        origin, (item, _) => then(item)
    )
    { }

    /// <summary>
    /// Async optional that acts on its value when it is there.
    /// </summary>
    public IfHas(IAsyncOptional<TValue> origin, Action<TValue> then) : this(
        origin,
        (item, _) =>
        {
            then(item);
            return default;
        }
    )
    { }
}
