using System.Threading;
using System.Threading.Tasks;

namespace Tonga;

/// <summary>
/// A fact that is checked asynchronously.
/// </summary>
public interface IAsyncFact
{
    /// <summary>
    /// Is the fact true?
    /// </summary>
    ValueTask<bool> IsTrue(CancellationToken cancellation = default);

    /// <summary>
    /// Is the fact false?
    /// </summary>
    ValueTask<bool> IsFalse(CancellationToken cancellation = default);
}
