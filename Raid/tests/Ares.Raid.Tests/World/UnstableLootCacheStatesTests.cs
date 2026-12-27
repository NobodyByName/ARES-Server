using Ares.Raid.World.Actors;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>The Uncovered Caches condition tag and the self-destruct lifecycle of unstable loot caches.</summary>
public sealed class UnstableLootCacheStatesTests
{
    private static readonly UnstableLootCacheTiming s_defaultTiming = new(TickingDurationMin: 10, TickingDurationMax: 20, FusingDuration: 3);

    [Fact]
    public void Condition_tag_matches_round_configuration_family()
    {
        Assert.Equal("RoundConfiguration.CacheThemAll", RoundConfigurationAssets.CacheThemAllContentTag);
    }

    [Fact]
    public void Armed_cache_starts_ticking_deterministically_and_detonates_even_after_release()
    {
        UnstableLootCacheStates first = new(s_defaultTiming, seed: 42, [[null], [null]]);
        UnstableLootCacheStates second = new(s_defaultTiming, seed: 42, [[null], [null]]);

        Assert.Equal(UnstableLootContainerState.Armed, first.Get(0).State);
        Assert.Equal(0, first.Get(0).TickingEndServerTime);
        Assert.True(first.Get(0).Searchable);

        Assert.True(first.TrySearch(0, player: 1, holdStartsAt: 100, volume: 1));
        Assert.True(second.TrySearch(0, player: 1, holdStartsAt: 100, volume: 1));

        UnstableLootCacheView view = first.Get(0);
        Assert.Equal(UnstableLootContainerState.Ticking, view.State);
        Assert.InRange(view.TickingEndServerTime, 110, 120);
        Assert.Equal(second.Get(0).TickingEndServerTime, view.TickingEndServerTime);

        // Leaving the cache does not stop or reset its countdown.
        first.Release(0, player: 1);
        Assert.Equal(UnstableLootContainerState.Ticking, first.Get(0).State);
        Assert.Equal(view.TickingEndServerTime, first.Get(0).TickingEndServerTime);

        // Before ticking ends, it stays ticking; at ticking end, it fuses.
        first.Tick(view.TickingEndServerTime - 0.1);
        Assert.Equal(UnstableLootContainerState.Ticking, first.Get(0).State);
        first.Tick(view.TickingEndServerTime);
        Assert.Equal(UnstableLootContainerState.Fusing, first.Get(0).State);
        Assert.Equal(view.TickingEndServerTime + s_defaultTiming.FusingDuration, first.Get(0).FusingEndServerTime);
        Assert.Empty(first.TakeDetonations());

        // At fusing end, it detonates once and refuses further searches.
        first.Tick(view.TickingEndServerTime + s_defaultTiming.FusingDuration);
        Assert.Equal(UnstableLootContainerState.Detonated, first.Get(0).State);
        Assert.False(first.Get(0).Searchable);
        Assert.Equal([0], first.TakeDetonations());
        Assert.Empty(first.TakeDetonations());
        Assert.False(first.TrySearch(0, player: 2, holdStartsAt: 200, volume: 1));

        // The untouched cache remains armed.
        Assert.Equal(UnstableLootContainerState.Armed, first.Get(1).State);
    }

    [Fact]
    public void Detonation_releases_a_searching_raider_and_trigger_is_one_shot()
    {
        UnstableLootCacheStates caches = new(new UnstableLootCacheTiming(5, 5, 2), seed: 7, [[null]]);

        Assert.True(caches.TryTrigger(0, world: 10));
        Assert.False(caches.TryTrigger(0, world: 11));
        Assert.Equal(15, caches.Get(0).TickingEndServerTime);

        Assert.True(caches.TrySearch(0, player: 99, holdStartsAt: 12, volume: 1));
        Assert.True(caches.Searches(0, 99));

        // Jumping past both ticking and fusing transitions straight through to detonated.
        caches.Tick(17);
        Assert.Equal(UnstableLootContainerState.Detonated, caches.Get(0).State);
        Assert.False(caches.Searches(0, 99));
        Assert.Equal([0], caches.TakeDetonations());
    }
}
