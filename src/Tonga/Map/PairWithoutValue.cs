using System;

namespace Tonga.Map;

/// <summary>
/// Pair that runs an action for its value and then throws an <see cref="ArgumentException"/>.
/// </summary>
public sealed class PairWithoutValue<TKey>(TKey key, Action act) : PairEnvelope<TKey, TKey>(
    new AsPair<TKey, TKey>(
        key,
        () =>
        {
            act();
            throw new ArgumentException("An action has been performed which returned no value.");
        }
    )
);
