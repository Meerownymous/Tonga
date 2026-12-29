using System;
using System.Collections.Generic;
using System.Threading;
using Tonga.Enumerable;

namespace Tonga.Map
{
    /// <summary>
    /// Map that builds a value when it is first asked for and keeps it.
    /// </summary>
    public sealed class Sticky<Key, Value>(Func<IMap<Key, Value>> source) : IMap<Key, Value>
    {
        private readonly Lock exclusive = new();
        private readonly Lazy<IMap<Key, Value>> origin = new(source);
        private readonly Dictionary<Key, Value> memory = new();

        /// <summary>
        /// Map that builds a value when it is first asked for and keeps it.
        /// </summary>
        public Sticky(IMap<Key, Value> source) : this(() => source)
        { }

        public Value this[Key key]
        {
            get
            {
                lock (this.exclusive)
                {
                    if (!this.memory.TryGetValue(key, out var value))
                    {
                        value = this.origin.Value[key];
                        this.memory[key] = value;
                    }
                    return value;
                }
            }
        }

        public ICollection<Key> Keys() => this.origin.Value.Keys();

        public Func<Value> Lazy(Key key) => () => this[key];

        public IEnumerable<IPair<Key, Value>> Pairs() =>
            this.Keys()
                .AsMapped(key => new AsPair<Key, Value>(key, () => this[key]));

        public IMap<Key, Value> With(IPair<Key, Value> pair) =>
            new AsMap<Key, Value>(() => [..this.Pairs(), pair]);
    }

    public static partial class MapSmarts
    {
        /// <summary>
        /// A map whose keys and values are sticky per value once retrieved for the first time time.
        /// </summary>
        public static IMap<Key,Value> AsSticky<Key, Value>(this IMap<Key, Value> origin) =>
            new Sticky<Key, Value>(origin);

        /// <summary>
        /// A map whose keys and values are sticky per value once retrieved for the first time time.
        /// </summary>
        public static IMap<Key, Value> AsSticky<Key, Value>(this Func<IMap<Key, Value>> origin) =>
            new Sticky<Key, Value>(origin);
    }
}
