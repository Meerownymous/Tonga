using Tonga.Enumerable;
using System.Threading.Tasks;
using System.Threading;
using System;
using Tonga.Scalar;
using Xunit;

namespace Tonga.Tests.Scalar
{
    public sealed class AsScalarTest
    {
        [Fact]
        public void DeliversValue()
        {
            Assert.Equal(
                "52 Degree North",
                "52 Degree North".AsScalar().Value()
            );
        }

        [Fact]
        public void SensesChanges()
        {
            var scalar =
                new AsScalar<int>(() => new Random().Next());

            Assert.NotEqual(
                scalar.Value(),
                scalar.Value()
            );
        }

        [Fact]
        public void MakesScalarOfEachItem()
        {
            Assert.Equal([1, 2], new[] { 1, 2 }.AsScalars().AsMapped(scalar => scalar.Value()));
        }

        [Fact]
        public void MakesScalarOfEachFunction()
        {
            Assert.Equal([1, 2], new Func<int>[] { () => 1, () => 2 }.AsScalars<int>().AsMapped(scalar => scalar.Value()));
        }

        [Fact]
        public async Task AwaitsTask()
        {
            Func<Task<int>> origin = () => Task.FromResult(7);

            Assert.Equal(7, await origin.AsScalar<int>().Value());
        }

        [Fact]
        public async Task HandsCancellationToTask()
        {
            using var source = new CancellationTokenSource();
            Func<CancellationToken, Task<CancellationToken>> origin = cancellation => Task.FromResult(cancellation);

            Assert.Equal(source.Token, await origin.AsScalar<CancellationToken>().Value(source.Token));
        }
    }
}
