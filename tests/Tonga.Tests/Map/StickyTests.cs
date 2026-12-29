using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tonga.Enumerable;
using Tonga.List;
using Tonga.Map;
using Xunit;

namespace Tonga.Tests.Map;

public sealed class StickyTests
{
    [Fact]
    public void RetrievesValueFromSource()
    {
        Assert.Equal(
            "one",
            (1, "one")
                .AsMap()
                .AsSticky()[1]
        );
    }

    [Fact]
    public void RemembersValue()
    {
        var map =
            1.AsOneTimePair(() => "one")
                .AsMap()
                .AsSticky();

        _ = map[1];

        Assert.Equal("one", map[1]);
    }

    [Fact]
    public void BuildsOnlyTheValueAskedFor()
    {
        var built = new List<int>();
        var map =
            new AsMap<int, string>(
                1.AsPair(() => { built.Add(1); return "one"; }),
                2.AsPair(() => { built.Add(2); return "two"; })
            ).AsSticky();
        _ = map[2];
        _ = map[2];

        Assert.Equal([2], built);
    }

    [Fact]
    public void BuildsNoValueForKeys()
    {
        var built = 0;
        1.AsPair(() => built++)
            .AsMap()
            .AsSticky()
            .Keys();

        Assert.Equal(0, built);
    }

    [Fact]
    public void BuildsNoValueForPairs()
    {
        var built = 0;
        1.AsPair(() => built++)
            .AsMap()
            .AsSticky()
            .Pairs()
            .AsList()
            .GetEnumerator()
            .MoveNext();

        Assert.Equal(0, built);
    }

    [Fact]
    public void RemembersValueReadThroughPair()
    {
        var map =
            1.AsOneTimePair(() => "one")
                .AsMap()
                .AsSticky();
        _ = map[1];

        Assert.Equal("one", map.Pairs().FirstOne().Value().Value());
    }

    [Fact]
    public void ReadsSourceOnce()
    {
        var reads = 0;
        var map =
            new Sticky<int, string>(() =>
            {
                reads++;
                return (1, "one").AsMap();
            });
        _ = map[1];
        _ = map[1];
        map.Keys();

        Assert.Equal(1, reads);
    }

    [Fact]
    public void BuildsValueAgainAfterFailure()
    {
        var attempts = 0;
        var map =
            1.AsPair(() => ++attempts == 1 ? throw new ArgumentException("Fails once") : "one")
                .AsMap()
                .AsSticky();
        Record.Exception(() => map[1]);

        Assert.Equal("one", map[1]);
    }

    [Fact]
    public void AnswersWithAddedPair()
    {
        Assert.Equal(
            "uno",
            (1, "one").AsMap()
                .AsSticky()
                .With((1, "uno").AsPair())[1]
        );
    }

    [Fact]
    public async Task BuildsValueOnceForManyThreads()
    {
        var built = 0;
        for (var round = 0; round < 20; round++)
        {
            var map =
                1.AsPair(() => Interlocked.Increment(ref built))
                    .AsMap()
                    .AsSticky();
            var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var readers =
                System.Linq.Enumerable.Range(0, 8)
                    .Select(async _ =>
                    {
                        await gate.Task;
                        return map[1];
                    })
                    .ToArray();
            gate.SetResult();
            await Task.WhenAll(readers);
        }

        Assert.Equal(20, built);
    }
}
