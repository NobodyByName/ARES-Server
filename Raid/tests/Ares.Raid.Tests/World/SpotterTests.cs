using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World;

/// <summary>A Spotter, the ARCs it came with and a scripted player on a flat floor through the raid's ARCs, with the shipped content.</summary>
public sealed class SpotterTests
{
    private const double Step = 1.0 / 30;
    private const ulong Target = 0x5151;
    private const string Head = "Head_01";
    private const string Frame = "Frame_01";

    private static readonly ArcSignals s_signals = Arcs.Spotter.Signals!;
    private static readonly Vector3D s_feet = new(600, 0, 0);

    private static ArcReinforcementProfile Profile => TestGameData.Raid.ArcReinforcement[Arcs.Spotter];

    [Fact]
    public void It_flies_high_and_sweeps_the_ground_with_its_scanner()
    {
        Sky sky = new(Arcs.Rocketeer);
        sky.Run(20);
        Assert.InRange(sky.Pose.Location.Z, 2000, 3000);
        ArcGunAim first = Assert.Single(sky.Raid.TurretAim(sky.Spotter).Guns);
        Assert.Equal((SpotterArc.ScannerPartId, ArcTurretAim.Locked, 0UL), (first.PartId, first.Mode, first.Target));
        Vector3D from = sky.Pose.Location;
        sky.Run(10);
        Assert.True(ArcRoutes.Distance(first.AimPoint, Assert.Single(sky.Raid.TurretAim(sky.Spotter).Guns).AimPoint) > 100);
        Assert.True(ArcRoutes.Distance(from, sky.Pose.Location) > 100);
        Assert.Equal([SnitchScanner.Idle], sky.States(SpotterArc.ScannerCapabilityId));
    }

    [Fact]
    public void It_notices_a_player_below_and_keeps_telling_the_arcs_around_where_they_are()
    {
        Sky sky = new(Arcs.Rocketeer);
        WorldArc wasp = sky.Raid.Spawn(Arcs.Wasp, new Vector3D(6500, 0, 400), default)!;
        sky.Stand(s_feet);
        sky.Until(() => sky.Alertness == ArcAiState.Combat, 60);
        sky.Until(() => sky.Alerts >= 3, 30);
        Assert.Equal(Target, sky.Raid.Target(wasp));
        Assert.Equal(ArcCallerPhase.Watching, sky.Raid.CallerPhase(sky.Spotter));
        Assert.Equal([s_signals.Alert.WindUp, .. s_signals.Alert.AfterWindUp, s_signals.Alert.AfterWindUp[^1], s_signals.Alert.Idle],
            sky.States(SpotterArc.AlertCapabilityId).Take(8));
        Assert.Contains(SnitchScanner.Combat, sky.States(SpotterArc.ScannerCapabilityId));

        double[] starts = [.. sky.Raid.FireLog(sky.Spotter).Since(0).OfType<ArcCapabilityEventMessage>()
            .Where(message => message.Event is { CapabilityId: SpotterArc.AlertCapabilityId, Type: CapabilityEventType.Start }).Select(message => message.Time)];
        Assert.All(starts.Zip(starts.Skip(1), (one, next) => next - one), gap => Assert.True(gap >= Profile.Alert.MinRepeatSeconds - 0.01));
        Assert.Equal(0, sky.Raid.ArrivalsPending);
    }

    [Fact]
    public void Without_its_head_or_sight_of_its_target_it_tells_no_one()
    {
        Sky blind = new(Arcs.Rocketeer);
        blind.Stand(s_feet);
        Assert.NotNull(blind.Raid.Break(blind.Spotter, Head));
        blind.Fight();
        blind.Run(15);
        Assert.Equal(0, blind.Alerts);

        Sky roofed = new(Arcs.Rocketeer, roof: true);
        roofed.Stand(s_feet);
        roofed.Fight();
        roofed.Run(15);
        Assert.Equal(0, roofed.Alerts);
    }

    [Fact]
    public void Once_the_arc_it_came_with_is_gone_it_flies_away_when_it_has_to_fight()
    {
        Sky sky = new(Arcs.Rocketeer);
        sky.Stand(s_feet);
        sky.Fight();
        sky.Run(8);
        Assert.Equal(ArcCallerPhase.Watching, sky.Raid.CallerPhase(sky.Spotter));
        Assert.NotNull(sky.Leader);
        sky.Raid.Kill(sky.Leader);
        sky.Until(() => sky.Raid.CallerPhase(sky.Spotter) == ArcCallerPhase.Leaving, 5);
        double height = sky.Pose.Location.Z;
        sky.Run(4);
        Assert.True(sky.Pose.Location.Z > height + 1500, $"{sky.Pose.Location.Z - height:0} cm up");
        sky.Until(() => sky.Raid.All[sky.Spotter.Index].Destroyed, Profile.Leave.MaxSeconds + 1);
        Assert.True(sky.Raid.All[sky.Spotter.Index].Left);
    }

    [Fact]
    public void With_only_small_arcs_it_leaves_but_stays_while_it_has_no_one_to_fight()
    {
        Sky sky = new(Arcs.Wasp);
        sky.Run(10);
        Assert.Equal(ArcCallerPhase.Watching, sky.Raid.CallerPhase(sky.Spotter));
        sky.Stand(s_feet);
        sky.Fight();
        sky.Run(0.5);
        Assert.Equal(ArcCallerPhase.Leaving, sky.Raid.CallerPhase(sky.Spotter));
        Assert.Equal(0, sky.Alerts);
    }

    [Fact]
    public void Its_parts_break_and_it_dies_into_a_wreck_on_the_ground()
    {
        Sky sky = new(Arcs.Rocketeer);
        sky.Run(3);
        ArcHealth health = sky.Raid.Health(sky.Spotter)!;
        Assert.Equal(80, health.FrameHealth);
        Assert.NotNull(sky.Raid.Break(sky.Spotter, "Thruster_L_01"));
        sky.Run(2);
        Assert.False(sky.Raid.IsWreck(sky.Spotter));
        Assert.InRange(sky.Pose.Location.Z, 1500, 3000);
        Assert.NotNull(sky.Raid.Break(sky.Spotter, Frame));
        Assert.True(sky.Raid.IsWreck(sky.Spotter));
        sky.Run(15);
        Assert.InRange(sky.Pose.Location.Z, -50, 200);
        Assert.Equal(SpotterArc.FramePartId, sky.Raid.SearchedPartId(sky.Spotter));
    }

    // The raid: a floor, the Spotter over it with the ARC it came with, and the player once they stand somewhere.
    private sealed class Sky
    {
        private readonly List<ArcSensedPlayer> _players = [];
        private int _frame;

        public Sky(ArcClass leader, bool roof = false)
        {
            ScriptedPlayer session = new();
            CollisionWorld world = Floor(roof);
            Raid = new WorldArcs(session.Raid.State.Replication, session.Raid.Imports, TestGameData.Raid.ArcMovement, world, TestGameData.Raid.ArcDamage, 0,
                TestGameData.Raid.ArcAwareness)
            {
                Players = () => _players,
                Reinforcement = TestGameData.Raid.ArcReinforcement,
            };
            ArcSpawner group = new("group", "group", string.Empty, new Vector3D(0, 0, 2200), 0, string.Empty, [], [], Profile.RoamRadius, 0);
            Leader = Raid.Spawn(leader, group, [], TestGameData.Raid.ArcMovement[leader], world, 1)!;
            Spotter = Raid.Spawn(Arcs.Spotter, group, [], TestGameData.Raid.ArcMovement[Arcs.Spotter], world, 2)!;
        }

        public WorldArcs Raid { get; }

        public WorldArc Leader { get; }

        public WorldArc Spotter { get; }

        public ArcPose Pose => Raid.Pose(Spotter);

        public int Alertness => Raid.AiState(Spotter).Alertness;

        public int Alerts => Raid.DamageEvents.Count(entry => entry.Name == WorldArcs.CallEventName && entry.Entry.Contains("alerted", StringComparison.Ordinal));

        public void Stand(Vector3D feet)
        {
            _players.Clear();
            _players.Add(new ArcSensedPlayer(Target, feet, default, CharacterStance.Stand, false, LocoMode.Still, null) { Status = PlayerStateStatus.Alive });
        }

        // Held in combat on the player, without having to notice them.
        public void Fight() => Assert.True(Raid.ForceAlertness(Spotter, new ArcForcedAlertness(ArcAiState.Combat, Target)));

        public IEnumerable<CapabilityStatePath> States(byte capability) => Raid.FireLog(Spotter).Since(0).OfType<ArcCapabilityStatesMessage>()
            .SelectMany(message => message.States).Where(change => change.CapabilityId == capability).Select(change => change.State);

        public void Run(double seconds) => Until(() => false, seconds, required: false);

        public void Until(Func<bool> done, double seconds, bool required = true)
        {
            for (int end = _frame + (int)Math.Round(seconds / Step); _frame < end;)
            {
                _frame++;
                Raid.Advance(_frame * Step);
                if (done())
                {
                    return;
                }
            }

            Assert.False(required, $"not reached within {seconds} s");
        }

        // Flat ground under everything, and a wide roof over the player's head.
        private static CollisionWorld Floor(bool roof)
        {
            MapCollisionBuilder builder = SyntheticMaps.Builder();
            int cell = builder.AddCell("/Game/Cell", []);
            int slab = builder.AddBody(SyntheticMaps.Body("/Game/Test/SM_Floor.SM_Floor", boxes: [SyntheticMaps.Box(new Vector3(50000, 50000, 10))]));
            PlacementFlags blocks = CollisionChannelMask.Of(GameCollisionChannels.Minion) | CollisionChannelMask.Of(GameCollisionChannels.AiVisibility);
            builder.AddPlacement(slab, cell, SyntheticMaps.At(0, 0, -10), blocks);
            if (roof)
            {
                builder.AddPlacement(slab, cell, SyntheticMaps.At(0, 0, 500), blocks);
            }

            return new CollisionWorld(builder.Build());
        }
    }
}
