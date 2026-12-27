using System.Collections;
using Ares.Raid.World.Players;

namespace Ares.Raid.Tests.World;

public sealed class BoundedLogTests
{
    [Fact]
    public void EmptyLog_HasZeroCountAndIsNotFull()
    {
        BoundedLog log = new(3);

        Assert.False(log.IsFull);
        Assert.Empty(log);
    }

    [Fact]
    public void Add_WithinCapacity_KeepsEntriesOldestFirst()
    {
        BoundedLog log = new(3);

        log.Add("first");
        log.Add("second");

        Assert.Equal(2, log.Count);
        Assert.False(log.IsFull);
        Assert.Equal("first", log[0]);
        Assert.Equal("second", log[1]);
        Assert.Equal(["first", "second"], log);
    }

    [Fact]
    public void Add_AtCapacity_MarksFullAndEvictsOldestOnOverflow()
    {
        BoundedLog log = new(3);

        log.Add("a");
        log.Add("b");
        log.Add("c");
        Assert.True(log.IsFull);
        Assert.Equal(3, log.Count);

        log.Add("d");
        log.Add("e");

        Assert.True(log.IsFull);
        Assert.Equal(3, log.Count);
        Assert.Equal(["c", "d", "e"], log);
        Assert.Equal("c", log[0]);
        Assert.Equal("e", log[2]);
    }

    [Fact]
    public void CapacityOne_ReplacesSingleEntry()
    {
        BoundedLog log = new(1);

        log.Add("first");
        Assert.True(log.IsFull);
        Assert.Equal(["first"], log);

        log.Add("second");
        Assert.True(log.IsFull);
        Assert.Equal("second", Assert.Single(log));
    }

    [Fact]
    public void Copy_PreservesEntriesAndCapacityIndependently()
    {
        BoundedLog original = new(2);
        original.Add("first");
        original.Add("second");

        BoundedLog copy = original.Copy();
        copy.Add("third");
        original.Add("other");

        Assert.Equal(["second", "other"], original);
        Assert.Equal(["second", "third"], copy);
    }

    [Fact]
    public void NonGenericEnumerator_YieldsEntriesOldestFirst()
    {
        BoundedLog log = new(2);
        log.Add("x");
        log.Add("y");

        List<string> items = [];
        foreach (object? item in (IEnumerable)log)
        {
            items.Add((string)item!);
        }

        Assert.Equal(["x", "y"], items);
    }
}
