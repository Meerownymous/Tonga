using System;
using System.Threading;
using System.Threading.Tasks;

namespace Tonga.Optional;

/// <summary>
/// Shorter ways to act on an <see cref="IAsyncOptional{TValue}"/>.
/// </summary>
public static partial class AsyncOptionalSmarts
{
    /// <summary>
    /// Acts on the value if there is one.
    /// </summary>
    public static IAsyncOptional<TValue> IfHas<TValue>(
        this IAsyncOptional<TValue> origin, Func<TValue, ValueTask> then
    ) =>
        origin.IfHas((item, _) => then(item));

    /// <summary>
    /// Acts on the value if there is one.
    /// </summary>
    public static IAsyncOptional<TValue> IfHas<TValue>(
        this IAsyncOptional<TValue> origin, Action<TValue> then
    ) =>
        origin.IfHas((item, _) =>
        {
            then(item);
            return default;
        });

    /// <summary>
    /// Acts if there is no value.
    /// </summary>
    public static IAsyncOptional<TValue> IfNot<TValue>(
        this IAsyncOptional<TValue> origin, Func<ValueTask> then
    ) =>
        origin.IfNot(_ => then());

    /// <summary>
    /// Acts if there is no value.
    /// </summary>
    public static IAsyncOptional<TValue> IfNot<TValue>(
        this IAsyncOptional<TValue> origin, Action then
    ) =>
        origin.IfNot(_ =>
        {
            then();
            return default;
        });

    /// <summary>
    /// A sync <see cref="IOptional{TValue}"/> as an async one. The sync optional is only asked when you await the result.
    /// </summary>
    public static IAsyncOptional<TValue> AsAsyncOptional<TValue>(this IOptional<TValue> origin) =>
        new AsyncOptSync<TValue>(origin);
}
