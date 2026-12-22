using Ares.Common.Game.Enemies;
using Ares.Raid.World.Actors;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World;

/// <summary>ARCs that sleep while no player is near them, and what wakes them.</summary>
public sealed class ArcDormancyTests
{
    private const double Step = 0.1;
    private const ulong Player = 0x5151;

    private static readonly Vector3D s_arc = new(0, 0, 1000);
    private static readonly Vector3D s_far = new(-1e6, -1e6, 0);

    private Vector3D _player = s_far;

    [Fact]
    public void An_arc_no_player_is_near_sleeps_until_one_comes()
    {
        WorldArcs arcs = Raid();
        WorldArc wasp = arcs.Spawn(Arcs.Wasp, s_arc, default)!;
        double time = Run(arcs, 0, 1);
        Assert.True(arcs.Sleeps(wasp));
        Assert.Equal((ArcAiState.Dormant, 0, 0UL), (arcs.AiState(wasp).Alertness, arcs.AiState(wasp).Awareness, arcs.AiState(wasp).Target));
        Assert.Equal(ArcAiState.Idle, arcs.Perception(wasp).Alertness);
        Assert.Equal(ArcCombatRecord.NeverFought, arcs.CombatRecord(wasp));

        // Awake before the player's client has it.
        _player = s_arc with { X = Arcs.Wasp.NetCullDistance + 1000 };
        time = Run(arcs, time, 1);
        Assert.False(arcs.Sleeps(wasp));
        Assert.Equal(ArcAiState.Idle, arcs.AiState(wasp).Alertness);

        _player = s_far;
        Run(arcs, time, 1);
        Assert.True(arcs.Sleeps(wasp));
    }

    [Fact]
    public void One_on_its_route_stays_where_it_fell_asleep_and_flies_on_once_awake()
    {
        WorldArcs arcs = Raid();
        ArcSpawner spawner = TestGameData.Raid.ArcSpawners.First(item => item is { EnemyTable: "EGT_StaticWorld_WaspSingle", Routes.Count: 1 });
        WorldArc wasp = arcs.Spawn(Arcs.Wasp, spawner, TestGameData.Dam.SplinePaths, TestGameData.Raid.ArcMovement[Arcs.Wasp], null, 11)!;
        double time = Run(arcs, 0, 1);
        Vector3D asleep = arcs.Pose(wasp).Location;
        time = Run(arcs, time, 60);
        Assert.Equal(asleep, arcs.Pose(wasp).Location);

        _player = asleep;
        Run(arcs, time, 1);
        Assert.InRange(ArcRoutes.Distance(asleep, arcs.Pose(wasp).Location), 0.01, 3000);
    }

    [Fact]
    public void A_shot_wakes_it_at_once()
    {
        WorldArcs arcs = Raid();
        WorldArc wasp = arcs.Spawn(Arcs.Wasp, s_arc, default)!;
        double time = Run(arcs, 0, 1);
        Assert.True(arcs.Sleeps(wasp));
        arcs.Provoke(wasp, Player, s_arc with { X = 50000 }, time);
        arcs.Advance(time + Step);
        Assert.False(arcs.Sleeps(wasp));
        Assert.Equal(ArcAiState.Combat, arcs.AiState(wasp).Alertness);
    }

    [Fact]
    public void One_an_operator_holds_stays_awake()
    {
        WorldArcs arcs = Raid();
        WorldArc wasp = arcs.Spawn(Arcs.Wasp, s_arc, default)!;
        arcs.ForceAlertness(wasp, new ArcForcedAlertness(ArcAiState.Idle, 0));
        Run(arcs, 0, 1);
        Assert.False(arcs.Sleeps(wasp));
        Assert.Equal(ArcAiState.Idle, arcs.AiState(wasp).Alertness);
    }

    [Fact]
    public void An_arc_with_a_distance_of_its_own_sleeps_in_sight()
    {
        WorldArcs arcs = Raid(profile => profile with { DormantDistance = 3000 });
        WorldArc wasp = arcs.Spawn(Arcs.Wasp, s_arc, default)!;
        _player = s_arc with { X = 3500 };
        double time = Run(arcs, 0, 1);
        Assert.True(arcs.Sleeps(wasp));
        _player = s_arc with { X = 2500 };
        Run(arcs, time, 1);
        Assert.False(arcs.Sleeps(wasp));
    }

    // The raid's ARCs, with one player wherever the test puts them.
    private WorldArcs Raid(Func<ArcAwarenessProfile, ArcAwarenessProfile>? change = null)
    {
        ScriptedPlayer session = new();
        Dictionary<ArcClass, ArcAwarenessProfile> awareness = TestGameData.Raid.ArcAwareness.ToDictionary(pair => pair.Key, pair => change?.Invoke(pair.Value) ?? pair.Value);
        return new WorldArcs(session.Raid.State.Replication, session.Raid.Imports, TestGameData.Raid.ArcMovement, null, TestGameData.Raid.ArcDamage, 0, awareness)
        {
            Dormancy = true,
            Players = () => [new ArcSensedPlayer(Player, _player, default, CharacterStance.Stand, false, LocoMode.Still, null)],
        };
    }

    private static double Run(WorldArcs arcs, double time, double seconds)
    {
        double end = time + seconds;
        for (; time < end; time += Step)
        {
            arcs.Advance(time);
        }

        return time;
    }
}
