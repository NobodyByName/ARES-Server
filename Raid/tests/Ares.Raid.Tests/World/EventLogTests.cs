using Ares.Raid.World;

namespace Ares.Raid.Tests.World;

public sealed class EventLogTests
{
    [Fact]
    public void Empty_log_has_zero_count_and_take_returns_empty()
    {
        EventLog<string> log = new();

        Assert.Empty(log);
        Assert.Empty(log.Take());
    }

    [Fact]
    public void Take_returns_entries_oldest_first_and_clears_log()
    {
        EventLog<string> log = new();
        log.Add("first");
        log.Add("second");
        log.Add("third");

        Assert.Equal(3, log.Count);
        Assert.Equal("second", log[1]);
        Assert.Equal(["first", "second", "third"], [.. log]);

        IReadOnlyList<string> taken = log.Take();
        Assert.Equal(["first", "second", "third"], taken);
        Assert.Empty(log);
        Assert.Empty(log.Take());

        log.Add("fourth");
        Assert.Equal(["fourth"], log.Take());
    }
}
