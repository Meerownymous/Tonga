using System.Collections.Generic;
using System;
using Tonga.Enumerable;
using Xunit;

namespace Tonga.Tests.Scalar;

public sealed class FirstOneTests
{
    [Fact]
    public void ThrowsCustomException()
    {
        Assert.Throws<InvalidOperationException>(() =>
            new Empty<string>()
                .FirstOne(new InvalidOperationException())
                .Value()
        );
    }

    [Fact]
    public void ReturnsFallBack()
    {
        Assert.Equal(
            "gotcha",
            new Empty<string>()
                .FirstOne("gotcha")
                .Value()
        );
    }

    [Fact]
    public void ReturnsFirstMatch()
    {
        Assert.Equal(
            "Max",
            ("hallo", "ich", "heisse", "Max")
                .AsEnumerable()
                .FirstOne(item => item.StartsWith("M"))
                .Value()
        );
    }

    [Fact]
    public void ReturnsFirstValue()
    {
        Assert.Equal(
            "hallo",
            ("hallo", "ich", "heisse", "Max")
                .AsEnumerable()
                .FirstOne()
                .Value()
        );
    }

    [Fact]
    public void HandsSourceToFallbackWhenNothingMatches()
    {
        Assert.Equal(
            2,
            new[] { 1, 2 }.FirstOne(number => number > 5, source => System.Linq.Enumerable.Count(source)).Value()
        );
    }

    [Fact]
    public void KeepsFunctionAsFallbackValue()
    {
        Func<IEnumerable<object>, object> fallback = _ => "called";

        Assert.Same(fallback, new FirstOne<object>(_ => false, new object[] { 1 }, fallback).Value());
    }
}
