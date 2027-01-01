using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace Tonga.Enumerable;

/// <summary>
/// Enumerable which remembers items it has already read.
/// </summary>
public class Sticky<T>(Func<IEnumerator<T>> source) : IEnumerable<T>
{
    private readonly Lock exclusive = new();
    private readonly Lazy<IEnumerator<T>> source = new(source);
    private readonly List<T> copy = [];

    /// <summary>
    /// Enumerable which remembers items it has already read.
    /// </summary>
    public Sticky(IEnumerable<T> source) : this(() => source)
    { }

    /// <summary>
    /// Enumerable which remembers items it has already read.
    /// </summary>
    public Sticky(Func<IEnumerable<T>> source) : this(() => source().GetEnumerator())
    { }

    /// <summary>
    /// Enumerable which remembers items it has already read.
    /// </summary>
    public Sticky(IEnumerator<T> source) : this(() => source)
    { }

    public IEnumerator<T> GetEnumerator()
    {
        var index = 0;
        while (this.Has(index))
        {
            yield return this.copy[index];
            index++;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();

    private bool Has(int index)
    {
        lock (this.exclusive)
        {
            var has = index < this.copy.Count;
            if (!has && this.source.Value.MoveNext())
            {
                this.copy.Add(this.source.Value.Current);
                has = true;
            }
            return has;
        }
    }
}

public static partial class EnumerableSmarts
{
    /// <summary>
    /// Enumerable which remembers items it has already read.
    /// </summary>
    public static IEnumerable<T> AsSticky<T>(this IEnumerable<T> source) => new Sticky<T>(source);

    /// <summary>
    /// Enumerable which remembers items it has already read.
    /// </summary>
    public static IEnumerable<T> AsSticky<T>(this Func<IEnumerable<T>> source) => new Sticky<T>(source);

    /// <summary>
    /// Enumerable which remembers items it has already read.
    /// </summary>
    public static IEnumerable<T> AsSticky<T>(this IEnumerator<T> source) => new Sticky<T>(source);

    /// <summary>
    /// Enumerable which remembers items it has already read.
    /// </summary>
    public static IEnumerable<T> AsSticky<T>(this Func<IEnumerator<T>> source) => new Sticky<T>(source);
}
