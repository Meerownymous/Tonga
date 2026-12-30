namespace Tonga;

/// <summary>
/// Pipe that takes an input and returns an output.
/// </summary>
public interface IPipe<in TIn, out TOut>
{
    /// <summary>
    /// Returns the output for an input.
    /// </summary>
    TOut Yield(TIn input);
}
