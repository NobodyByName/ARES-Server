using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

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

    // Clients still have it in its sleep, so it must not freeze on the move there, nor jump when it wakes up.
    [Theory]
    [InlineData(nameof(Arcs.Comet), false)]
    [InlineData(nameof(Arcs.Comet), true)]
    [InlineData(nameof(Arcs.Tick), false)]
    [InlineData(nameof(Arcs.Tick), true)]
    [InlineData(nameof(Arcs.Shredder), false)]
    [InlineData(nameof(Arcs.Shredder), true)]
    public void One_on_the_ground_stops_before_it_sleeps_and_goes_on_from_there(string name, bool shot)
    {
        WorldArcs arcs = Raid(profile => profile with { DormantDistance = 8000 }, Floor());
        ArcClass type = Arcs.All.Single(item => item.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        WorldArc arc = arcs.Spawn(type, s_arc with { Z = 60 }, default)!;
        _player = s_arc with { X = 7000 };
        double time = Until(arcs, 0, 120, () => Speed(arcs.Pose(arc)) > 50);
        Assert.Equal(ArcAiState.Idle, arcs.Perception(arc).Alertness);

        _player = s_far;
        time = Until(arcs, time, 30, () => arcs.Sleeps(arc));
        ArcPose asleep = arcs.Pose(arc);
        Assert.InRange(Speed(asleep), 0, 1);
        time = Run(arcs, time, 60);
        Assert.True(arcs.Sleeps(arc));
        Assert.Equal(asleep, arcs.Pose(arc));

        if (shot)
        {
            arcs.Provoke(arc, Player, s_arc with { X = 50000 }, time);
        }
        else
        {
            _player = s_arc with { X = 7000 };
        }

        time = Until(arcs, time, 1, () => !arcs.Sleeps(arc));
        Run(arcs, time, Step);
        Assert.InRange(ArcRoutes.Distance(asleep.Location, arcs.Pose(arc).Location), 0, 50);
    }

    [Fact]
    public void A_rocket_or_fire_reaches_a_sleeping_arc()
    {
        WorldArcs arcs = Raid(collision: Floor());
        WorldArc tick = arcs.Spawn(Arcs.Tick, s_arc with { Z = 60 }, default)!;
        WorldArc turret = arcs.Spawn(Arcs.Turret, s_arc with { X = 5000, Z = 60 }, default)!;
        double time = Until(arcs, 0, 30, () => arcs.Sleeps(tick) && arcs.Sleeps(turret));
        ArcHealth health = arcs.Health(turret)!;
        double whole = health.FrameHealth;
        Assert.True(arcs.Ignite(turret, health.Model.Parts[health.Model.FramePartId].Bone, BurningEffects.IncendiaryRounds, 7, time));
        time = Run(arcs, time, 1);
        Assert.InRange(health.FrameHealth, 0, whole - 0.1);

        ArcExplosion explosion = TestGameData.Raid.Data.ArcExplosions.ByClass[Arcs.Pop.Class.Class].Explosions[0];
        Assert.NotNull(arcs.Explode(explosion, arcs.Pose(tick).Location, new RoundShooter(1, 7, Player, s_far, false), time));
        arcs.Advance(time);
        Assert.False(arcs.Sleeps(tick));
        Assert.True(arcs.IsWreck(tick));
    }

    private static double Speed(ArcPose pose) => ArcRoutes.Distance(default, pose.Velocity);

    private static CollisionWorld Floor()
    {
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int body = builder.AddBody(SyntheticMaps.Body("/Game/Test/SM_Floor.SM_Floor", boxes: [SyntheticMaps.Box(new Vector3(20000, 20000, 10))]));
        builder.AddPlacement(body, builder.AddCell("/Game/Cell", []), SyntheticMaps.At(0, 0, -10), CollisionChannelMask.Of(GameCollisionChannels.Minion));
        return new CollisionWorld(builder.Build());
    }

    // The raid's ARCs, with one player wherever the test puts them.
    private WorldArcs Raid(Func<ArcAwarenessProfile, ArcAwarenessProfile>? change = null, CollisionWorld? collision = null)
    {
        ScriptedPlayer session = new();
        Dictionary<ArcClass, ArcAwarenessProfile> awareness = TestGameData.Raid.ArcAwareness.ToDictionary(pair => pair.Key, pair => change?.Invoke(pair.Value) ?? pair.Value);
        return new WorldArcs(session.Raid.State.Replication, session.Raid.Imports, TestGameData.Raid.ArcMovement, collision, TestGameData.Raid.ArcDamage, 0, awareness)
        {
            Dormancy = true,
            Blast = new ArcBlast(collision, PlayerStartCapsule.Group),
            GroundData = new ArcGroundData(TestGameData.Raid.ArcGround, null),
            Players = () => [new ArcSensedPlayer(Player, _player, default, CharacterStance.Stand, false, LocoMode.Still, null)],
        };
    }

    private static double Until(WorldArcs arcs, double time, double seconds, Func<bool> done)
    {
        for (double end = time + seconds; time < end; time += Step)
        {
            arcs.Advance(time);
            if (done())
            {
                return time + Step;
            }
        }

        throw new InvalidOperationException($"not reached within {seconds} s");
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
