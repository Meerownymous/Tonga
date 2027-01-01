using Tonga.Enumerable;
using Xunit;

namespace Tonga.Tests.Enumerable
{
    public class StickyTests
    {
        [Fact]
        public void ChangesOfSourceAreIgnored()
        {
            var content = 0;
            var items =
                new Sticky<string>(
                    new Repeated<string>(
                        () =>
                        {
                            content++;
                            return content.ToString();
                        },
                        1
                    )
                );

            Assert.Equal(
                new global::Tonga.Text.Joined(" ", items).Str(),
                new global::Tonga.Text.Joined(" ", items).Str()
            );

        }

        [Fact]
        public void AnswersFromMemoryAfterSourceEnded()
        {
            var reads = 0;
            var items =
                new Sticky<int>(
                    new Mapped<int, int>(
                        item =>
                        {
                            reads++;
                            return item;
                        },
                        new[] { 1, 2 }
                    )
                );
            foreach (var _ in items) { }
            foreach (var _ in items) { }

            Assert.Equal(2, reads);
        }

        [Fact]
        public void ContinuesAfterInterruptedPass()
        {
            var items = new Sticky<int>(new[] { 1, 2, 3 });
            foreach (var _ in items) break;

            Assert.Equal([1, 2, 3], items);
        }
    }
}

