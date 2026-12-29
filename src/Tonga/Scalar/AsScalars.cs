using System;
using System.Collections.Generic;
using Tonga.Enumerable;

namespace Tonga.Scalar;

/// <summary>
/// One scalar for each function.
/// </summary>
public sealed class AsScalars<T>(IEnumerable<Func<T>> origins) : EnumerableEnvelope<IScalar<T>>(
    origins.AsMapped(origin => origin.AsScalar())
)
{
    /// <summary>
    /// One scalar for each item.
    /// </summary>
    public AsScalars(IEnumerable<T> items) : this(
        items.AsMapped<T, Func<T>>(item => () => item)
    )
    { }
}
