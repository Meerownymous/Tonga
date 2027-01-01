namespace Tonga;

/// <summary>
/// Input that can be added to a dictionary.
/// </summary>
public interface IMapInput<Key, Value>
{
    /// <summary>
    /// Adds the input to a dictionary.
    /// </summary>
    /// <param name="dict"></param>
    /// <returns>Updated dictionary</returns>
    IMap<Key, Value> Merged(IMap<Key, Value> dict);

    /// <summary>
    /// Access the raw IMapInput.
    /// </summary>
    /// <returns>Itself as IDictInput.</returns>
    IMapInput<Key, Value> Self();
}
