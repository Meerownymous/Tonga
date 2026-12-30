using System;
using System.Threading;
using System.Threading.Tasks;

namespace Tonga.Scalar;

/// <summary>
/// Anything awaitable as an <see cref="IAsyncScalar{T}"/>. Building it costs nothing. The work starts when you await the
/// value.
/// </summary>
public sealed class AsAsyncScalar<T>(Func<CancellationToken, ValueTask<T>> origin) : IAsyncScalar<T>
{
    /// <summary>
    /// Anything awaitable as an <see cref="IAsyncScalar{T}"/>.
    /// </summary>
    public AsAsyncScalar(Func<ValueTask<T>> origin) : this(_ => origin())
    { }

    /// <summary>
    /// A ready value as an <see cref="IAsyncScalar{T}"/>.
    /// </summary>
    public AsAsyncScalar(T value) : this(_ => new ValueTask<T>(value))
    { }

    /// <summary>
    /// A sync <see cref="IScalar{T}"/> as an <see cref="IAsyncScalar{T}"/>.
    /// </summary>
    public AsAsyncScalar(IScalar<T> origin) : this(_ => new ValueTask<T>(origin.Value()))
    { }

    public ValueTask<T> Value(CancellationToken cancellation = default) => origin(cancellation);
}

public static partial class ScalarSmarts
{
    /// <summary>
    /// Anything awaitable as an <see cref="IAsyncScalar{T}"/>.
    /// </summary>
    public static IAsyncScalar<T> AsScalar<T>(this Func<ValueTask<T>> origin) =>
        new AsAsyncScalar<T>(origin);

    /// <summary>
    /// Anything awaitable as an <see cref="IAsyncScalar{T}"/>.
    /// </summary>
    public static IAsyncScalar<T> AsScalar<T>(this Func<CancellationToken, ValueTask<T>> origin) =>
        new AsAsyncScalar<T>(origin);

    /// <summary>
    /// A sync <see cref="IScalar{T}"/> as an <see cref="IAsyncScalar{T}"/>.
    /// </summary>
    public static IAsyncScalar<T> AsAsyncScalar<T>(this IScalar<T> origin) =>
        new AsAsyncScalar<T>(origin);

    /// <summary>
    /// A function that produces a <see cref="Task{T}"/> as an <see cref="IAsyncScalar{T}"/>.
    /// </summary>
    public static IAsyncScalar<T> AsScalar<T>(this Func<Task<T>> origin) =>
        new AsAsyncScalar<T>(async () => await origin());

    /// <summary>
    /// A function that produces a <see cref="Task{T}"/> as an <see cref="IAsyncScalar{T}"/>.
    /// </summary>
    public static IAsyncScalar<T> AsScalar<T>(this Func<CancellationToken, Task<T>> origin) =>
        new AsAsyncScalar<T>(async cancellation => await origin(cancellation));
}
