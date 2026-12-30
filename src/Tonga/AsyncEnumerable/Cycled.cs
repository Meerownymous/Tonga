using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Tonga.AsyncEnumerable;

/// <summary>
/// An <see cref="IAsyncEnumerable{T}"/> that starts again from the beginning when it has ended. An empty source just ends.
/// </summary>
public sealed class Cycled<T>(IAsyncEnumerable<T> enumerable) : IAsyncEnumerable<T>
{
    /// <summary>
    /// The given items, starting again from the beginning when they have ended.
    /// </summary>
    public Cycled(params T[] items) : this(items.AsAsyncEnumerable())
    { }

    public async IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellation = default)
    {
        var copies = new List<T>();
        await foreach (var item in enumerable.WithCancellation(cancellation))
        {
            copies.Add(item);
            yield return item;
        }

        if (copies.Count == 0)
            yield break;

        var current = -1;
        while (true)
        {
            cancellation.ThrowIfCancellationRequested();
            current++;
            if (current >= copies.Count)
            {
                current = 0;
            }
            yield return copies[current];
        }
    }
}

public static partial class AsyncEnumerableSmarts
{
    /// <summary>
    /// An <see cref="IAsyncEnumerable{T}"/> that starts again from the beginning when it has ended.
    /// </summary>
    public static IAsyncEnumerable<T> AsCycled<T>(this IAsyncEnumerable<T> source) => new Cycled<T>(source);
}
