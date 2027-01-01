namespace Tonga.Pipe;

/// <summary>
/// Pipe whose output depends on a condition.
/// </summary>
public sealed class Conditional<In, Out>(
    System.Func<In, bool> condition,
    System.Func<In, Out> ifYes,
    System.Func<In, Out> ifNo
) : PipeEnvelope<In, Out>(
    new AsPipe<In, Out>(input => condition(input) ? ifYes(input) : ifNo(input))
)
{
    /// <summary>
    /// Pipe whose output depends on a condition.
    /// </summary>
    public Conditional(
        IFact condition,
        System.Func<In, Out> ifYes,
        System.Func<In, Out> ifNo
    ) : this(
        _ => condition.IsTrue(),
        ifYes,
        ifNo
    )
    { }

    /// <summary>
    /// Pipe whose output depends on a condition.
    /// </summary>
    public Conditional(
        IFact condition,
        IPipe<In, Out> ifYes,
        IPipe<In, Out> ifNo
    ) : this(
        _ => condition.IsTrue(),
        ifYes.Yield,
        ifNo.Yield
    )
    { }

    /// <summary>
    /// Pipe whose output depends on a condition.
    /// </summary>
    public Conditional(
        System.Func<In, bool> condition,
        IPipe<In, Out> ifYes,
        IPipe<In, Out> ifNo
    ) : this(
        condition,
        ifYes.Yield,
        ifNo.Yield
    )
    { }
}
