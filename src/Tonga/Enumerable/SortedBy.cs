

using System;
using System.Collections;
using System.Collections.Generic;

namespace Tonga.Enumerable;

/// <summary>
/// An <see cref="IEnumerable{T}"/> sorted by the given <see cref="Comparer{T}"/>.
/// </summary>
public sealed class SortedBy<T, TKey>(
    Func<T, TKey> subjectExtraction,
    Comparer<TKey> cmp,
    IEnumerable<T> src
) : IEnumerable<T> where TKey : IComparable<TKey>
{
    /// <summary>
    /// An <see cref="IEnumerable{T}"/> of the given items, sorted with the default comparer.
    /// </summary>
    /// <param name="swap">func to swap the type to a sortable type</param>
    /// <param name="src">enumerable to sort</param>
    public SortedBy(Func<T, TKey> swap, params T[] src) : this(
        swap,
        Comparer<TKey>.Default,
        src
    )
    { }

    /// <summary>
    /// An <see cref="IEnumerable{T}"/> sorted by the given <see cref="Comparer{T}"/>.
    /// </summary>
    /// <param name="swap">func to swap the type to a sortable type</param>
    /// <param name="src">enumerable to sort</param>
    public SortedBy(Func<T, TKey> swap, IEnumerable<T> src) : this(
        swap,
        Comparer<TKey>.Default,
        src
    )
    { }

    /// <summary>
    /// An <see cref="IEnumerable{T}"/> sorted by the given <see cref="Comparer{T}"/>.
    /// </summary>
    public SortedBy(Func<T, TKey> swap, Comparison<TKey> compare, IEnumerable<T> src) : this(
        swap,
        Comparer<TKey>.Create(compare),
        src
    )
    { }

    public IEnumerator<T> GetEnumerator()
    {
        foreach (var item in Sorted(src, cmp, subjectExtraction))
        {
            yield return item;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();

    private static List<T> Sorted(
        IEnumerable<T> src,
        Comparer<TKey> cmp,
        Func<T, TKey> subjectExtraction
    )
    {
        var list = new List<T>(src);
        list.Sort((a, b) => cmp.Compare(subjectExtraction(a), subjectExtraction(b)));
        return list;
    }
}

/// <summary>
/// An <see cref="IEnumerable{T}"/> sorted by the given <see cref="Comparer{T}"/>.
/// </summary>
public static partial class EnumerableSmarts
{
    /// <summary>
    /// An <see cref="IEnumerable{T}"/> of the given items, sorted with the default comparer.
    /// </summary>
    public static IEnumerable<T> AsSortedBy<T, TKey>(this T[] src, Func<T, TKey> swap) where TKey : IComparable<TKey> =>
        new SortedBy<T, TKey>(swap, src);


    /// <summary>
    /// An <see cref="IEnumerable{T}"/> sorted by the given <see cref="Comparer{T}"/>.
    /// </summary>
    /// <param name="swap">func to swap the type to a sortable type</param>
    /// <param name="src">enumerable to sort</param>
    public static IEnumerable<T> AsSortedBy<T, TKey>(this IEnumerable<T> src, Func<T, TKey> swap) where TKey : IComparable<TKey> =>
        new SortedBy<T, TKey>(swap, src);

    /// <summary>
    /// An <see cref="IEnumerable{T}"/> sorted by the given <see cref="Comparer{T}"/>.
    /// </summary>
    /// <param name="swap">func to swap the type to a sortable type</param>
    /// <param name="cmp">comparer</param>
    /// <param name="src">enumerable to sort</param>
    public static IEnumerable<T> AsSortedBy<T, TKey>(this IEnumerable<T> src, Func<T, TKey> swap, Comparer<TKey> cmp) where TKey : IComparable<TKey> =>
        new SortedBy<T, TKey>(swap, cmp, src);
}

