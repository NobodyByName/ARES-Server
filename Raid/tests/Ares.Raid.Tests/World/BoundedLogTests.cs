using Ares.Raid.World.Players;

namespace Ares.Raid.Tests.World;

public sealed class BoundedLogTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Rejects_non_positive_capacity(int capacity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new BoundedLog(capacity));
    }

    [Fact]
    public void Keeps_newest_entries_up_to_capacity_and_copies_independently()
    {
        BoundedLog log = new(2);
        Assert.False(log.IsFull);

        log.Add("a");
        log.Add("b");
        Assert.True(log.IsFull);

        BoundedLog copy = log.Copy();
        log.Add("c");

        Assert.Equal(["b", "c"], log);
        Assert.Equal(["a", "b"], copy);
    }
}
