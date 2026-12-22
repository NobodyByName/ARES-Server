using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Navigation;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>A Snitch and a scripted player on a flat floor through the raid's ARCs, with the shipped content.</summary>
public sealed class SnitchTests
{
    private const double Step = 1.0 / 30;
    private const ulong Target = 0x5151;
    private const double FloorHeight = 0;
    private const string Head = "Head_01";
    private const string Frame = "Frame_01";

    // Where the operator puts it, at a standing player's head height, and where the player stands.
    private static readonly Vector3D s_place = new(0, 0, FloorHeight + 170);
    private static readonly Vector3D s_feet = new(600, 0, FloorHeight);

    private static ArcReinforcementProfile Profile => TestGameData.Raid.ArcReinforcement[Arcs.Snitch];

    [Fact]
    public void Placed_by_hand_it_flies_high_and_sweeps_the_ground()
    {
        Sky sky = new();
        sky.Run(20);

        Assert.Null(sky.Snitch.Spawner);
        Assert.InRange(sky.Pose.Location.Z - FloorHeight, 2000, 3000);
        ArcGunAim first = Assert.Single(sky.Arcs.TurretAim(sky.Snitch).Guns);
        Assert.Equal((SnitchArc.ScannerPartId, ArcTurretAim.Locked, 0UL, 2), (first.PartId, first.Mode, first.Target, first.UnknownKind));
        Assert.InRange(first.AimPoint.Z, FloorHeight - 100, FloorHeight + 100);
        Vector3D from = sky.Pose.Location;
        sky.Run(3);
        ArcGunAim second = Assert.Single(sky.Arcs.TurretAim(sky.Snitch).Guns);
        Assert.True(ArcRoutes.Distance(first.AimPoint, second.AimPoint) > 300);
        Assert.True(second.UnknownStamp > first.UnknownStamp);
        sky.Run(10);
        Assert.True(ArcRoutes.Distance(from, sky.Pose.Location) > 100);

        // Its scanner started and shows it idle; nothing else happened.
        Assert.Equal([(SnitchScanner.CapabilityId, CapabilityEventType.Start, 0UL)], sky.Events().Select(entry => (entry.CapabilityId, entry.Type, entry.Target)));
        Assert.Equal([SnitchScanner.Idle], sky.States(SnitchScanner.CapabilityId));
    }

    [Fact]
    public void It_sees_a_player_only_where_its_scanner_points()
    {
        ArcAwareness near = Looked(new Vector3D(600, 0, 0));
        ArcAwareness away = Looked(new Vector3D(-3000, 0, 0));

        Assert.True(near.AwarenessOf(Target) > 0);
        Assert.Equal(0, away.AwarenessOf(Target));
        return;

        static ArcAwareness Looked(Vector3D gaze)
        {
            ArcAwareness awareness = new(TestGameData.Raid.ArcAwareness[Arcs.Snitch]) { Gaze = gaze };
            awareness.Look(new ArcPose(new Vector3D(0, 0, 2200), default, Math.PI, 0, true), [Player(new Vector3D(600, 0, 0))], null, 1);
            return awareness;
        }
    }

    [Fact]
    public void It_notices_a_player_below_turns_alert_then_fights_and_alerts_the_arcs_around()
    {
        Sky sky = new();
        WorldArc wasp = sky.Arcs.Spawn(Arcs.Wasp, new Vector3D(4500, 0, FloorHeight + 400), default)!;
        sky.Stand(s_feet);
        sky.Until(() => sky.Alertness == ArcAiState.Alert, 60);
        Assert.Equal(Target, sky.Arcs.Target(sky.Snitch));
        sky.Until(() => sky.Alertness == ArcAiState.Combat, 30);
        ArcGunAim aim = Assert.Single(sky.Arcs.TurretAim(sky.Snitch).Guns);
        Assert.Equal((ArcTurretAim.Tracking, Target), (aim.Mode, aim.Target));

        sky.Until(() => sky.Log.Any(line => line.Contains("alerted", StringComparison.Ordinal)), 10);
        sky.Run(0.2);
        Assert.Equal([SnitchScanner.Idle, SnitchScanner.Alert, SnitchScanner.Combat], sky.States(SnitchScanner.CapabilityId));
        Assert.Equal(SnitchSignals.Windup, sky.States(SnitchSignals.AlertCapabilityId).First());
        Assert.True(sky.Arcs.AiState(wasp).Alertness >= ArcAiState.Alert);
        Assert.Equal(Target, sky.Arcs.Target(wasp));
    }

    [Fact]
    public void Left_alone_it_calls_once_the_group_arrives_near_the_player_alert_and_it_leaves()
    {
        Sky sky = new();
        sky.Stand(s_feet);
        sky.Fight();
        sky.Until(() => sky.Phase == ArcCallerPhase.Holding, 30);
        double held = sky.Now;
        sky.Until(() => sky.Arcs.ArrivalsPending > 0, 15);
        Assert.InRange(sky.Now - held, Profile.Call.HoldSeconds + Profile.Call.WindUpSeconds, Profile.Call.HoldSeconds + Profile.Call.WindUpSeconds + 0.2);
        double called = sky.Now;
        sky.Until(() => sky.Arcs.All.Count > 1, 10);
        Assert.True(sky.Now - called >= Profile.Arrival.MinDelaySeconds);
        sky.Until(() => sky.Arcs.ArrivalsPending == 0, 5);

        WorldArc[] arrived = [.. sky.Arcs.All.Skip(1)];
        Assert.Equal([Arcs.Hornet, Arcs.Wasp, Arcs.Wasp], arrived.Select(arc => arc.Class).OrderBy(arc => arc.Name, StringComparer.Ordinal));
        Assert.All(arrived, arc => Assert.Same(arrived[0].Spawner, arc.Spawner));
        Assert.All(arrived, arc => Assert.InRange(ArcRoutes.Distance(sky.Arcs.Pose(arc).Location, s_feet), 0, 5000));
        Assert.All(arrived, arc => Assert.Equal(Target, sky.Arcs.Target(arc)));
        Assert.All(arrived, arc => Assert.True(sky.Arcs.AiState(arc).Alertness >= ArcAiState.Alert));

        CapabilityStatePath[] call = [SnitchSignals.Windup, .. SnitchSignals.AfterWindup, SnitchSignals.AfterWindup[^1], SnitchSignals.Idle];
        sky.Until(() => sky.Phase == ArcCallerPhase.Leaving, 10);
        Assert.Equal(call, sky.States(SnitchSignals.CallCapabilityId));
        double height = sky.Pose.Location.Z;
        sky.Run(5);
        Assert.True(sky.Pose.Location.Z > height + 1000);
        sky.Until(() => sky.Arcs.All[0].Destroyed, Profile.Leave.MaxSeconds);
        Assert.True(sky.Arcs.All[0].Left);
        sky.Run(10);
        Assert.Equal(4, sky.Arcs.All.Count);

        // Everything it told clients is one unbroken sequence.
        byte[] sequence = [.. sky.Sequence()];
        Assert.Equal(Enumerable.Range(0, sequence.Length).Select(number => (byte)number), sequence.Order());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Shot_down_or_without_its_player_before_the_call_is_out_nothing_comes(bool shotDown)
    {
        Sky sky = new();
        sky.Stand(s_feet);
        sky.Fight();
        sky.Until(() => sky.States(SnitchSignals.CallCapabilityId).Any(), 45);
        sky.Run(1);
        if (shotDown)
        {
            Assert.NotNull(sky.Arcs.Break(sky.Snitch, Frame));
        }
        else
        {
            sky.Arcs.ForceAlertness(sky.Snitch, null);
            sky.Stand(s_feet, PlayerStateStatus.Dead);
        }

        sky.Run(20);
        WorldArc remaining = Assert.Single(sky.Arcs.All);
        Assert.Equal(0, sky.Arcs.ArrivalsPending);
        Assert.Contains(sky.Log, line => line.Contains("cut short", StringComparison.Ordinal));
        Assert.Equal([CapabilityEventType.Start, CapabilityEventType.Reset, CapabilityEventType.Stop],
            sky.Events().Where(entry => entry.CapabilityId == SnitchSignals.CallCapabilityId).Select(entry => entry.Type));
        Assert.Equal(SnitchSignals.Idle, sky.States(SnitchSignals.CallCapabilityId).Last());
        Assert.False(remaining.Destroyed);
    }

    [Fact]
    public void Without_its_head_it_alerts_no_one_but_still_calls()
    {
        Sky sky = new();
        sky.Stand(s_feet);
        Assert.NotNull(sky.Arcs.Break(sky.Snitch, Head));
        sky.Fight();
        sky.Until(() => sky.Arcs.ArrivalsPending > 0, 45);
        Assert.DoesNotContain(sky.Events(), entry => entry.CapabilityId == SnitchSignals.AlertCapabilityId);
    }

    [Fact]
    public void Its_parts_break_and_it_dies_into_a_wreck_on_the_ground()
    {
        Sky sky = new();
        sky.Run(5);
        Assert.NotNull(sky.Arcs.Break(sky.Snitch, "LargeFlap_L_01"));
        Assert.NotNull(sky.Arcs.Break(sky.Snitch, "Thruster_01"));
        sky.Run(2);
        Assert.False(sky.Arcs.IsWreck(sky.Snitch));
        Assert.NotNull(sky.Arcs.Break(sky.Snitch, Frame));
        Assert.True(sky.Arcs.IsWreck(sky.Snitch));
        Assert.NotEmpty(sky.Arcs.Health(sky.Snitch)!.Debris.Entries);
        sky.Run(15);
        Assert.InRange(sky.Pose.Location.Z - FloorHeight, -50, 300);
        Assert.Single(sky.Arcs.All);
    }

    [Fact]
    public void On_the_dam_a_snitch_notices_a_player_standing_under_open_sky_and_its_group_arrives_near_them()
    {
        MapData dam = TestGameData.Dam;
        CollisionWorld world = new(MapCollisionLoader.Load(RealGameData.Directory, dam.WorldName, out string? problem) ?? throw new InvalidOperationException(problem))
        {
            Air = new AirNavigation(dam.AirNavigation),
        };
        PlayerStart[] open = [.. dam.PlayerStarts.Where(start => world.WithoutFoliage.Raycast(start.RootLocation with { Z = start.RootLocation.Z + 100 }, Vector3.UnitZ, 30000,
            GameCollisionChannels.Minion, CollisionComplexity.Simple) is null)];
        foreach (PlayerStart start in new[] { open[0], open[open.Length / 2], open[^1] })
        {
            Vector3D root = start.RootLocation;
            Vector3D feet = root with { Z = world.GroundHeight(root.X, root.Y, root.Z + 100, 1000, CollisionChannelMask.Of(GameCollisionChannels.Minion)) ?? root.Z };
            Sky sky = new(world, new Vector3D(feet.X + 600, feet.Y, feet.Z + 170));
            sky.Stand(feet);
            sky.Until(() => sky.Alertness > ArcAiState.Idle, 60);
            sky.Until(() => sky.Arcs.All.Count == 4, 60);
            Assert.All(sky.Arcs.All.Skip(1), arc => Assert.InRange(ArcRoutes.Distance(sky.Arcs.Pose(arc).Location, feet), 0, 5000));
        }
    }

    // Flat ground under everything.
    private static CollisionWorld Floor()
    {
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        builder.AddPlacement(builder.AddBody(SyntheticMaps.Body("/Game/Test/SM_Floor.SM_Floor", boxes: [SyntheticMaps.Box(new Vector3(50000, 50000, 10))])), cell,
            SyntheticMaps.At(0, 0, (float)FloorHeight - 10), CollisionChannelMask.Of(GameCollisionChannels.Minion));
        return new CollisionWorld(builder.Build());
    }

    private static ArcSensedPlayer Player(Vector3D feet, PlayerStateStatus status = PlayerStateStatus.Alive) =>
        new(Target, feet, default, CharacterStance.Stand, false, LocoMode.Still, null) { Status = status };

    // The raid: a floor, the Snitch over it, and the player once they stand somewhere.
    private sealed class Sky
    {
        private readonly List<ArcSensedPlayer> _players = [];
        private int _frame;

        public Sky(CollisionWorld? world = null, Vector3D? place = null)
        {
            ScriptedPlayer session = new();
            Arcs = new WorldArcs(session.Raid.State.Replication, session.Raid.Imports, TestGameData.Raid.ArcMovement, world ?? Floor(), TestGameData.Raid.ArcDamage, 0,
                TestGameData.Raid.ArcAwareness)
            {
                Players = () => _players,
                Shooting = TestGameData.Raid.ArcShooting,
                Reinforcement = TestGameData.Raid.ArcReinforcement,
            };
            Snitch = Arcs.Spawn(Structs.Game.Enemies.Arcs.Snitch, place ?? s_place, default)!;
        }

        public WorldArcs Arcs { get; }

        public WorldArc Snitch { get; }

        public double Now => _frame * Step;

        public ArcPose Pose => Arcs.Pose(Snitch);

        public int Alertness => Arcs.AiState(Snitch).Alertness;

        public ArcCallerPhase? Phase => Arcs.CallerPhase(Snitch);

        public IEnumerable<string> Log => Arcs.DamageEvents.Where(entry => entry.Name == WorldArcs.CallEventName).Select(entry => entry.Entry);

        public void Stand(Vector3D feet, PlayerStateStatus status = PlayerStateStatus.Alive)
        {
            _players.Clear();
            _players.Add(Player(feet, status));
        }

        // Held in combat on the player, without having to notice them.
        public void Fight() => Assert.True(Arcs.ForceAlertness(Snitch, new ArcForcedAlertness(ArcAiState.Combat, Target)));

        public IEnumerable<CapabilityEvent> Events() => Arcs.FireLog(Snitch).Since(0).OfType<ArcCapabilityEventMessage>().Select(message => message.Event);

        public IEnumerable<CapabilityStatePath> States(byte capability) => Changes().Where(change => change.CapabilityId == capability).Select(change => change.State);

        public IEnumerable<byte> Sequence() => Events().Select(entry => entry.Sequence).Concat(Changes().Select(change => change.Sequence));

        public void Run(double seconds) => Until(() => false, seconds, required: false);

        public void Until(Func<bool> done, double seconds, bool required = true)
        {
            for (int end = _frame + (int)Math.Round(seconds / Step); _frame < end;)
            {
                _frame++;
                Arcs.Advance(_frame * Step);
                if (done())
                {
                    return;
                }
            }

            Assert.False(required, $"not reached within {seconds} s");
        }

        private IEnumerable<CapabilityStateChange> Changes() => Arcs.FireLog(Snitch).Since(0).OfType<ArcCapabilityStatesMessage>().SelectMany(message => message.States);
    }
}
