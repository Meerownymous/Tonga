

using System;
using System.Collections.Generic;
using Tonga.Enumerable;

namespace Tonga.Scalar;

/// <summary>
/// An <see cref="IScalar{T}"/> that calls the given function on every request.
/// </summary>
/// <typeparam name="T"></typeparam>
public sealed class AsScalar<T>(Func<T> origin) : IScalar<T>
{
    /// <summary>
    /// An <see cref="IScalar{T}"/> with the given value.
    /// </summary>
    /// <param name="src">func to cache result from</param>
    public AsScalar(T src) : this(() => src)
    {
    }

    /// <summary>
    /// Get the value.
    /// </summary>
    /// <returns>the value</returns>
    public T Value() => origin();
}

public static partial class ScalarSmarts
{
    /// <summary>
    /// An <see cref="IScalar{T}"/> that calls the given function on every request.
    /// </summary>
    /// <param name="src">func to cache result from</param>
    public static IScalar<T> AsScalar<T>(this Func<T> src) => new AsScalar<T>(src);

    /// <summary>
    /// An <see cref="IScalar{T}"/> with the given value.
    /// </summary>
    /// <param name="src">func to cache result from</param>
    public static IScalar<T> AsScalar<T>(this T src) => new AsScalar<T>(src);

    /// <summary>
    /// An <see cref="IScalar{T}"/> with the given value.
    /// </summary>
    /// <param name="src">func to cache result from</param>
    public static IEnumerable<IScalar<T>> AsScalars<T>(this IEnumerable<T> src) =>
        src.AsMapped(item => item.AsScalar());

    /// <summary>
    /// An <see cref="IScalar{T}"/> that calls the given function on every request.
    /// </summary>
    /// <param name="src">func to cache result from</param>
    public static IEnumerable<IScalar<T>> AsScalars<T>(this IEnumerable<Func<T>> src) =>
        src.AsMapped(item => item.AsScalar());
}
