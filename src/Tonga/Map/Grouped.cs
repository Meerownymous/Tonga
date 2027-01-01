using System.Collections.Generic;
using System.Linq;
using Tonga.Enumerable;
using Tonga.List;

namespace Tonga.Map
{
    /// <summary>
    /// Groups a list into keys and lists of values with the given functions.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="Key"></typeparam>
    /// <typeparam name="Value"></typeparam>
    public sealed class Grouped<T, Key, Value> : MapEnvelope<Key, IList<Value>>
    {
        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="src">Source Enumerable</param>
        /// <param name="key">Function to convert Source Type to Key Type</param>
        /// <param name="value">Function to convert Source Type to Value Type</param>
        public Grouped(IEnumerable<T> src, System.Func<T, Key> key, System.Func<T, Value> value) : base(
            new AsMap<Key, IList<Value>>(() =>
                src
                    .GroupBy(key, value)
                    .AsMapped(group => (group.Key, (IList<Value>)new AsList<Value>(group)).AsPair())
            )
        )
        { }
    }

    public static partial class MapSmarts
    {
        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="src">Source Enumerable</param>
        /// <param name="key">Function to convert Source Type to Key Type</param>
        /// <param name="value">Function to convert Source Type to Value Type</param>
        public static IMap<Key, IList<Value>> AsGrouped<T, Key, Value>(
            this IEnumerable<T> src,
            System.Func<T, Key> key,
            System.Func<T, Value> value
        )
            => new Grouped<T, Key, Value>(src, key, value);
    }
}
