

using System;
using System.Collections.Generic;

using Tonga.Scalar;

namespace Tonga.Enumerable
{
    /// <summary>
    /// The smallest item in the given <see cref="IEnumerable{T}"/>.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public sealed class Minimum<T>(IEnumerable<Func<T>> items) : ScalarEnvelope<T>(() =>
    {
        var e = items.GetEnumerator();
        if (!e.MoveNext())
        {
            throw new ArgumentException("Can't find smaller element in an empty iterable");
        }

        T min = e.Current();
        while (e.MoveNext())
        {
            T next = e.Current();
            if (next.CompareTo(min) < 0)
            {
                min = next;
            }
        }
        return min;
    }) where T : IComparable<T>
    {
        /// <summary>
        /// The smallest item in the given <see cref="IEnumerable{T}"/>.
        /// </summary>
        /// <param name="items">scalars of items to compare</param>
        public Minimum(params IScalar<T>[] items) : this(items.AsMapped(item => item.Value()))
        { }

        /// <summary>
        /// The smallest item in the given <see cref="IEnumerable{T}"/>.
        /// </summary>
        /// <param name="items">items to compare</param>
        public Minimum(IEnumerable<T> items) : this(items.AsMapped<T,Func<T>>(item => () => item))
        { }

        /// <summary>
        /// The smallest item in the given <see cref="IEnumerable{T}"/>.
        /// </summary>
        /// <param name="items">items to compare</param>
        public Minimum(IEnumerable<IScalar<T>> items) : this(items.AsMapped(item => item.Value()))
        { }

        /// <summary>
        /// The smallest of the given items.
        /// </summary>
        /// <param name="items">items to compare</param>
        public Minimum(params T[] items) : this(items.AsMapped<T,Func<T>>(item => () => item))
        { }

        /// <summary>
        /// The smallest item in the given <see cref="IEnumerable{T}"/>.
        /// </summary>
        /// <param name="items"><see cref="Func{TResult}"/> functions which retrieve items to compare</param>
        public Minimum(params Func<T>[] items) : this(items.AsEnumerable())
        { }
    }

    public static partial class EnumerableSmarts
    {
        /// <summary>
        /// The smallest item in the given <see cref="IEnumerable{T}"/>.
        /// </summary>
        /// <param name="items"><see cref="Func{TResult}"/> functions which retrieve items to compare</param>
        public static IScalar<T> Minimum<T>(this Func<T>[] items)
            where T : IComparable<T>
            => new Minimum<T>(items);

        /// <summary>
        /// The smallest item in the given <see cref="IEnumerable{T}"/>.
        /// </summary>
        /// <param name="items">items to compare</param>
        public static IScalar<T> Minimum<T>(this IEnumerable<T> items)
            where T : IComparable<T>
            => new Minimum<T>(items);

        /// <summary>
        /// The smallest of the given items.
        /// </summary>
        /// <param name="items">items to compare</param>
        public static IScalar<T> Minimum<T>(this T[] items)
            where T : IComparable<T>
            => new Minimum<T>(items);

        /// <summary>
        /// The smallest item in the given scalars.
        /// </summary>
        /// <param name="items">items to compare</param>
        public static IScalar<T> Minimum<T>(this IScalar<T>[] items)
            where T : IComparable<T>
            => new Minimum<T>(items);

        /// <summary>
        /// The smallest item in the given <see cref="IEnumerable{T}"/>.
        /// </summary>
        /// <param name="items">items to compare</param>
        public static IScalar<T> Minimum<T>(this IEnumerable<Func<T>> items)
            where T : IComparable<T>
            => new Minimum<T>(items);
    }
}
