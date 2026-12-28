using System.Collections.Immutable;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>Lifts and moving platforms over time, including data-layer filtering, reversal, and switch cooldowns.</summary>
public sealed class LiftStatesTests
{
    private const string Layer = "Condition";
    private const string Cell = "/Game/Map/Cell";
    private const long Player = 42;

    private static readonly ImmutableArray<LiftGroup> s_groups =
    [
        new(null, MovablePlatformState.Start, 10, [new MovableLift(Cell, "MastLift_1")], [Switch("A"), Switch("B")]),
        new(Layer, MovablePlatformState.End, 8, [new MovableLift(Cell, "CargoLift_1")], [Switch("C")]),
    ];

    [Fact]
    public void Only_a_raid_with_present_lifts_has_them()
    {
        Assert.Null(LiftStates.Of([], []));
        Assert.Null(LiftStates.Of([s_groups[1]], []));

        LiftStates lifts = LiftStates.Of(s_groups, [])!;
        Assert.Equal((true, false), (lifts.Present(0), lifts.Present(1)));
        Assert.False(lifts.Hold(2, Player, 100));

        LiftStates withLayer = LiftStates.Of(s_groups, [Layer])!;
        Assert.True(withLayer.Present(1));
        Assert.True(withLayer.IsAtEnd(1));
        Assert.True(withLayer.Hold(2, Player, 100));
    }

    [Fact]
    public void Switches_move_a_lift_between_start_and_end_and_track_departures()
    {
        LiftStates lifts = LiftStates.Of(s_groups, [])!;
        Assert.Equal(new LiftState(MovablePlatformState.Start), lifts.Get(0));
        Assert.True(lifts.IsAtStart(0));
        Assert.False(lifts.IsMoving(0));

        Assert.True(lifts.Hold(0, Player, 100));
        Assert.Equal(CurrentInteractionState.Ongoing, lifts.Switch(0).Interaction);
        lifts.Advance(100.4);
        Assert.Empty(lifts.TakeStarted());

        lifts.Advance(100.5);
        Assert.Equal(new LiftState(MovablePlatformState.MovingToEnd, 100.5, 0), lifts.Get(0));
        Assert.True(lifts.IsMoving(0));
        Assert.Equal([(0, MovablePlatformState.Start)], lifts.TakeStarted());
        Assert.Empty(lifts.TakeStarted());

        lifts.Advance(110.4);
        Assert.True(lifts.IsMoving(0));
        lifts.Advance(110.5);
        Assert.True(lifts.IsAtEnd(0));
        Assert.False(lifts.IsMoving(0));

        Assert.True(lifts.Hold(1, Player, 120));
        lifts.Advance(120.5);
        Assert.Equal(new LiftState(MovablePlatformState.MovingToStart, 120.5, 0), lifts.Get(0));
        Assert.Equal([(0, MovablePlatformState.End)], lifts.TakeStarted());
        lifts.Advance(130.5);
        Assert.True(lifts.IsAtStart(0));
        Assert.Equal(2, lifts.Moves);
    }

    [Fact]
    public void Pressing_a_switch_mid_travel_reverses_direction_with_swapped_progress()
    {
        LiftStates lifts = LiftStates.Of(s_groups, [])!;
        Press(lifts, 0, 100);
        Press(lifts, 1, 104);

        Assert.Equal(new LiftState(MovablePlatformState.MovingToStart, 104, 6), lifts.Get(0));
        Assert.Equal([(0, MovablePlatformState.Start)], lifts.TakeStarted());

        lifts.Advance(107.9);
        Assert.True(lifts.IsMoving(0));
        lifts.Advance(108.0);
        Assert.True(lifts.IsAtStart(0));
    }

    [Fact]
    public void Switch_release_and_cooldown_match_bridge_lever_behavior()
    {
        LiftStates lifts = LiftStates.Of(s_groups, [], switchSeconds: 2.0)!;
        Assert.False(lifts.Release(Player));
        Assert.True(lifts.Hold(0, Player, 10));
        Assert.False(lifts.Hold(0, Player + 1, 10));
        Assert.True(lifts.Release(Player));
        lifts.Advance(11);
        Assert.Equal((0, CurrentInteractionState.Idle), (lifts.Moves, lifts.Switch(0).Interaction));

        Press(lifts, 0, 50);
        Assert.Equal((true, CurrentInteractionState.SuccessDisabled), (lifts.Switch(0).Engaged, lifts.Switch(0).Interaction));
        Assert.False(lifts.Hold(0, Player, 50.1));
        Assert.Equal(CurrentInteractionState.Idle, lifts.Switch(1).Interaction);
        lifts.Advance(51.9);
        Assert.True(lifts.Switch(0).Engaged);
        lifts.Advance(52.0);
        Assert.Equal((false, CurrentInteractionState.Idle), (lifts.Switch(0).Engaged, lifts.Switch(0).Interaction));
    }

    [Fact]
    public void Lift_devices_finds_placed_lifts_by_cell_and_actor()
    {
        LiftDevices devices = new(s_groups);
        Assert.Equal(0, devices.Find(Cell, "MastLift_1"));
        Assert.Equal(1, devices.Find(Cell, "CargoLift_1"));
        Assert.Null(devices.Find(Cell, "Missing"));
    }

    [Fact]
    public void Lift_catalog_and_player_lifts_expose_switches_and_empty_ready_counts()
    {
        MapData emptyMap = new SyntheticGameData().Build().Maps[0];
        ReplicationContext replication = new(GameReplication.Catalog, [KnownEnums.NetRole], new Dictionary<ulong, string>());
        Assert.Null(LiftCatalog.Of(replication, new MapPaths(emptyMap), emptyMap));

        MapData withLifts = new SyntheticGameData().WithMap(content => content with { Lifts = s_groups }).Build().Maps[0];
        LiftCatalog catalog = LiftCatalog.Of(replication, new MapPaths(withLifts), withLifts)!;
        ulong interaction = catalog.Switches.Interaction(0);
        Assert.Equal(0, catalog.Switches.Find(interaction));

        PlayerLifts playerLifts = new(new ChannelRange(0, 0), new ChannelRange(0, 0), LiftStates.Of(s_groups, []), catalog);
        Assert.Equal(0, playerLifts.Ready);
        Assert.Equal(0, playerLifts.Switches);
        Assert.True(playerLifts.Knows(null!, interaction));
    }

    private static void Press(LiftStates lifts, int switchIndex, double at)
    {
        Assert.True(lifts.Hold(switchIndex, Player, at - 0.5));
        lifts.Advance(at);
    }

    private static PowerSwitchPlacement Switch(string actor) =>
        new(Cell, actor, default, new BunkerInteraction(StandardInteractionType.Hold, 0, 0.5, null), []);
}
