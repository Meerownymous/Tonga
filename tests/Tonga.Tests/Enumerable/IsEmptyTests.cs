using Tonga.Enumerable;
using Xunit;

namespace Tonga.Tests.Enumerable;

public sealed class IsEmptyTests
{
    [Fact]
    public void KnowsTrue()
    {
        Assert.True(
            new Empty<int>()
                .IsEmpty()
                .IsTrue()
        );
    }

    [Fact]
    public void KnowsFalse()
    {
        Assert.False(
            1.AsSingle()
                .IsEmpty()
                .IsTrue()
        );
    }

    [Fact]
    public void KnowsEmptyArray() =>
        Assert.True(
            new IsEmpty<int>()
                .IsTrue()
        );

    [Fact]
    public void KnowsFilledArray() =>
        Assert.False(
            new[] { 1, 2 }
                .IsEmpty()
                .IsTrue()
        );
}
