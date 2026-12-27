using Ares.Raid.World.Actors;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>When flocks of birds are scared (<see cref="BirdFlockStates"/>).</summary>
public sealed class BirdFlockStatesTests
{
    private static readonly Vector3D s_near = new(900, 0, 0);
    private static readonly Vector3D s_far = new(1100, 0, 0);

    [Fact]
    public void A_flock_is_scared_while_a_raider_is_within_its_radius()
    {
        BirdFlockStates flocks = Flocks(null);
        flocks.Advance(0, [s_far]);
        Assert.Equal((false, false), (flocks.Scared(0), flocks.Known(0)));

        flocks.Advance(1, [s_far, s_near]);
        Assert.Equal((true, true, 1), (flocks.Scared(0), flocks.Known(0), flocks.Disturbed));

        // Clients that have it are told that it can come back.
        flocks.Advance(2, [s_far]);
        Assert.Equal((false, true), (flocks.Scared(0), flocks.Known(0)));
    }

    [Fact]
    public void Who_is_near_is_looked_up_a_few_times_a_second_only()
    {
        BirdFlockStates flocks = Flocks(null);
        flocks.Advance(10, []);
        flocks.Advance(10 + (BirdFlockStates.CheckSeconds / 2), [s_near]);
        Assert.False(flocks.Scared(0));
        flocks.Advance(10 + BirdFlockStates.CheckSeconds, [s_near]);
        Assert.True(flocks.Scared(0));
    }

    [Fact]
    public void A_flock_the_raid_does_not_have_stays_as_it_is()
    {
        BirdFlockStates without = Flocks("Birds");
        without.Advance(0, [s_near]);
        Assert.Equal((false, false), (without.Scared(0), without.Known(0)));

        without.Disturb(s_near, radius: 5000);
        Assert.Equal((false, false), (without.Scared(0), without.Known(0)));

        BirdFlockStates with = Flocks("Birds", "Birds");
        with.Advance(0, [s_near]);
        Assert.True(with.Scared(0));
    }

    [Fact]
    public void An_impact_scares_a_flock_within_its_trigger_radius_or_the_impact_radius()
    {
        BirdFlockStates flocks = Flocks(null);
        flocks.Advance(0, [s_far]);
        Assert.Equal((false, false), (flocks.Scared(0), flocks.Known(0)));

        // Outside both trigger radius (1000) and impact radius (500): unaffected.
        flocks.Disturb(s_far, radius: 500);
        Assert.Equal((false, false), (flocks.Scared(0), flocks.Known(0)));

        // Inside trigger radius with default radius (0): scared immediately and survives the next Advance check.
        flocks.Disturb(s_near);
        Assert.Equal((true, true, 1), (flocks.Scared(0), flocks.Known(0), flocks.Disturbed));
        flocks.Advance(1, [s_far]);
        Assert.Equal((true, true), (flocks.Scared(0), flocks.Known(0)));

        // Clears on the following check when no raider is near.
        flocks.Advance(1 + BirdFlockStates.CheckSeconds, [s_far]);
        Assert.Equal((false, true), (flocks.Scared(0), flocks.Known(0)));

        // Outside trigger radius (1000) but inside impact radius (1500): scared.
        flocks.Disturb(s_far, radius: 1500);
        Assert.True(flocks.Scared(0));
        flocks.Advance(2, [s_far]);
        Assert.True(flocks.Scared(0));
        flocks.Advance(2 + BirdFlockStates.CheckSeconds, [s_far]);
        Assert.False(flocks.Scared(0));
    }

    [Fact]
    public void A_map_without_birds_has_no_state() => Assert.Null(BirdFlockStates.Of([], []));

    private static BirdFlockStates Flocks(string? layer, params string[] active) => BirdFlockStates.Of([new BirdFlock("Cell", layer, "Birds_1", default, 1000)], active)!;
}
