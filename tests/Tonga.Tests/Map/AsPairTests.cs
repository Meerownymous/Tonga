using System.Collections.Generic;
using System;
using Tonga.Map;
using Xunit;

namespace Tonga.Tests.Map;

public sealed class AsPairTests
{
    [Fact]
    public void SensesChanges()
    {
        var pair = 1.AsPair(() => Guid.NewGuid().ToString());
        Assert.NotEqual(pair.Value(), pair.Value());
    }

    [Fact]
    public void BuildsValue()
    {
        Assert.Equal(
            "value",
            "key".AsPair(() => "value")
                .Value()
        );
    }

    [Fact]
    public void BuildsValueLazily()
    {
        Assert.Equal(
            "key",
            new AsPair<string, int>("key", () => throw new ApplicationException()).Key()
        );
    }

    [Fact]
    public void KnowsAboutBeingLazy()
    {
        Assert.True("2".AsPair(() => "4").IsLazy());
    }

    [Fact]
    public void KnowsAboutBeingNotLazy()
    {
        Assert.False(
            ("2","4")
                .AsPair()
                .IsLazy()
        );
    }

    [Fact]
    public void RunsActionForValue()
    {
        var acted = false;
        var pair = "key".AsPair(() => { acted = true; });
        Record.Exception(() => pair.Value());

        Assert.True(acted);
    }

    [Fact]
    public void ThrowsAfterActionForValue()
    {
        Assert.Throws<ArgumentException>(() => "key".AsPair(() => { }).Value());
    }

    [Fact]
    public void KeepsActionAsValue()
    {
        Action act = () => { };

        Assert.Same(act, new AsPair<string, Action>("key", act).Value());
    }

    [Fact]
    public void TakesValueOfKeyValuePair()
    {
        Assert.Equal("value", new KeyValuePair<string, string>("key", "value").AsPair().Value());
    }
}
