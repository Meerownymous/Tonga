using System;
using Tonga.Scalar;
using Xunit;

namespace Tonga.Tests.Scalar
{
    public sealed class RetryTest
    {
        [Fact]
        public void RunsScalarMultipleTimes()
        {
            Assert.Equal(
                0,
                new RetryOnError<int>(
                    () =>
                    {
                        if (new Random().NextDouble() > 0.3d)
                        {
                            throw new ArgumentException("May happen");
                        }
                        return 0;
                    },
                    int.MaxValue
                ).Value()
            );
        }

        [Fact]
        public void RetriesUntilExitMatches()
        {
            var attempts = 0;
            var scalar =
                new AsScalar<int>(() =>
                {
                    attempts++;
                    throw new ArgumentException("Fails each time");
                }).AsRetrying(attempt => attempt >= 2);
            Record.Exception(() => scalar.Value());

            Assert.Equal(2, attempts);
        }
    }
}
