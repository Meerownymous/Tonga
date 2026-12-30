

namespace Tonga;

/// <summary>
/// Representation of a number.
/// </summary>
public interface INumber
{
    /// <summary>
    /// The number as a long.
    /// </summary>
    /// <returns>the long</returns>
    long Long();

    /// <summary>
    /// The number as an int.
    /// </summary>
    /// <returns>the integer</returns>
    int Int();

    /// <summary>
    /// The number as a double.
    /// </summary>
    /// <returns>the double</returns>
    double Double();

    /// <summary>
    /// The number as a float.
    /// </summary>
    /// <returns>the float</returns>
    float Float();
}
