namespace Tonga.Pipe;

/// <summary>
/// A function as a pipe.
/// </summary>
public sealed class AsPipe<In, Out>(System.Func<In,Out> forge) : IPipe<In, Out>
{
    public AsPipe(Out fix) : this(_ => fix)
    { }

    /// <summary>
    /// Returns the output for the input.
    /// </summary>
    public Out Yield(In input) => forge(input);
}

public static partial class PipeSmarts
{
    /// <summary>
    /// A function as a pipe.
    /// </summary>
    public static IPipe<In, Out> AsPipe<In, Out>(this System.Func<In, Out> yield) =>
        new AsPipe<In, Out>(yield);

    /// <summary>
    /// A function as a pipe.
    /// </summary>
    public static IPipe<In, In> AsPipe<In>(this System.Func<In, In> yield) =>
        new AsPipe<In, In>(yield);
}
