

using System.Collections;
using System.Collections.Generic;

namespace Tonga.Enumerable;

/// <summary>
/// An <see cref="IEnumerable{Tests}"/> which skips a given number of items.
/// </summary>
/// <typeparam name="T"></typeparam>
public sealed class Skipped<T>(IEnumerable<T> enumerable, int skip) : IEnumerable<T>
{
    public IEnumerator<T> GetEnumerator()
    {
        var skipped = 0;
        foreach(var item in enumerable)
        {
            if (skipped < skip)
            {
                skipped++;
            }
            else yield return item;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();
}

/// <summary>
/// An <see cref="IEnumerable{Tests}"/> which skips a given number of items.
/// </summary>
public static partial class EnumerableSmarts
{
    /// <summary>
    /// An <see cref="IEnumerable{Tests}"/> which skips a given number of items.
    /// </summary>
    /// <param name="enumerable">enumerable to skip items in</param>
    /// <param name="skip">how many to skip</param>
    public static IEnumerable<T> AsSkipped<T>(this IEnumerable<T> enumerable, int skip) => new Skipped<T>(enumerable, skip);
}
