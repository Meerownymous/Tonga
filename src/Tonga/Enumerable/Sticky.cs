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
    private bool ended;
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
        if (!ended)
        {
            foreach (var item in Partial())
            {
                yield return item;
            }
        }
        else
        {
            foreach (var item in Full())
            {
                yield return item;
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();

    private IEnumerable<T> Partial()
    {
        var i = 0;
        var enumerator = this.source.Value;
        while (true)
        {
            bool hasValue;
            lock (exclusive)
            {
                if (i >= copy.Count)
                {
                    hasValue = enumerator.MoveNext();
                    if (hasValue)
                        copy.Add(enumerator.Current);
                }
                else
                {
                    hasValue = true;
                }
            }

            if (hasValue)
                yield return copy[i];
            else
            {
                this.ended = true;
                break;
            }
            i++;
        }
    }

    private IEnumerable<T> Full()
    {
        foreach(var item in this.copy)
        {
            yield return item;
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
