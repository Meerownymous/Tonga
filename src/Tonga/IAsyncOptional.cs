using System;
using System.Threading;
using System.Threading.Tasks;

namespace Tonga;

/// <summary>
/// A value which may or may not be there, materialised asynchronously.
/// Unlike <see cref="IOptional{TValue}"/>, nothing blocks: both the presence check
/// and the value are awaited.
/// <para>
/// <see cref="IfHas"/> and <see cref="IfNot"/> only build the chain. The actions they
/// take run when the optional is materialised, which is every time <see cref="Has"/>
/// or <see cref="Value"/> is awaited. On <see cref="Value"/> they run before the value
/// is handed back, and before the throw when there is none.
/// </para>
/// </summary>
public interface IAsyncOptional<TValue>
{
    /// <summary>
    /// Is a value there?
    /// </summary>
    ValueTask<bool> Has(CancellationToken cancellation = default);

    /// <summary>
    /// Acts on the value if there is one.
    /// </summary>
    IAsyncOptional<TValue> IfHas(Func<TValue, CancellationToken, ValueTask> then);

    /// <summary>
    /// Acts if there is no value.
    /// </summary>
    IAsyncOptional<TValue> IfNot(Func<CancellationToken, ValueTask> then);

    /// <summary>
    /// Access the value. Throws if there is none.
    /// </summary>
    ValueTask<TValue> Value(CancellationToken cancellation = default);
}
