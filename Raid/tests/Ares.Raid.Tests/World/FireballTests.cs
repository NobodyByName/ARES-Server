using System.Numerics;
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

/// <summary>A Fireball on a floor with a scripted player, through the raid's ARCs.</summary>
public sealed class FireballTests
{
    private const double Step = 1.0 / 30;
    private const ulong Target = 0x5151;
    private const double FloorHeight = 500;

    private static readonly Vector3D s_place = new(100000, 100000, FloorHeight + 100);
    private static readonly Vector3D s_feet = new(101500, 100000, FloorHeight);

    [Fact]
    public void It_drops_to_the_floor_and_notices_a_player_near_it()
    {
        Yard yard = new();
        yard.Run(2);
        Assert.InRange(yard.Pose.Location.Z, FloorHeight + 25, FloorHeight + 50);

        yard.Player(yard.Pose.Location with { X = yard.Pose.Location.X + 400, Z = FloorHeight });
        yard.Until(() => yard.Arcs.Perception(yard.Arc).Alertness == ArcAiState.Combat, 10);
    }

    [Fact]
    public void It_rolls_up_to_its_target_opens_and_burns_it()
    {
        Yard yard = new();
        yard.Player(s_feet);
        yard.Fight();
        yard.Until(() => yard.Animations[FireballArc.WeaponsAnimation].PlayMode == ArcAnimationPlayMode.Forward, 15);
        Assert.InRange(ArcRoutes.Distance(yard.Pose.Location, s_feet), 0, 500);

        yard.Until(() => yard.Landed > 0, 5);
        TurretStates states = Arcs.Fireball.Flamethrower!.Patterns[0].States;
        Assert.Equal([states.Windup, states.Ready, states.Shot, states.Wait, states.PatternEnd], yard.States().Take(5));
    }

    [Fact]
    public void Its_flame_ends_once_its_target_is_out_of_range()
    {
        Yard yard = new();
        yard.Player(s_feet);
        yard.Fight();
        yard.Until(() => yard.Landed > 0, 20);

        yard.Players.Clear();
        yard.Player(s_feet with { X = s_feet.X + 1500 });
        yard.Run(2);
        int landed = yard.Landed;
        yard.Run(0.5);
        Assert.Equal(landed, yard.Landed);
        Assert.Contains(Arcs.Fireball.Flamethrower!.Patterns[0].States.Idle, yard.States());
    }

    [Fact]
    public void Its_flame_does_not_reach_behind_a_wall()
    {
        Yard yard = new(s_feet.X - 120);
        yard.Player(s_feet);
        yard.Fight();
        yard.Until(() => yard.States().Contains(Arcs.Fireball.Flamethrower!.Patterns[0].States.PatternEnd), 25);
        Assert.InRange(yard.Pose.Location.X, s_feet.X - 500, s_feet.X - 120);
        Assert.Equal(0, yard.Landed);
    }

    [Fact]
    public void Destroyed_it_closes_stops_burning_and_leaves_its_wreck()
    {
        Yard yard = new();
        yard.Player(s_feet);
        yard.Fight();
        yard.Until(() => yard.Landed > 0, 20);

        Assert.Equal(FireballArc.FramePartId, yard.Arcs.Break(yard.Arc, "Frame_01"));
        yard.Run(0.2);
        int landed = yard.Landed;
        yard.Run(2);
        Assert.Equal(landed, yard.Landed);
        Assert.Equal(ArcAnimationPlayMode.Backward, yard.Animations[FireballArc.WeaponsAnimation].PlayMode);
        Assert.Equal([(uint)FireballArc.RootPartId, FireballArc.CenterAxisPartId, FireballArc.LeftArmPartId, FireballArc.RightArmPartId],
            yard.Arcs.Health(yard.Arc)!.Debris.Entries.Select(entry => entry.Id & 0xFF).Order().ToArray());
    }

    // A large floor with a Fireball above it, the raid clock advanced a frame at a time.
    private sealed class Yard
    {
        private int _frame;

        public Yard(double? wall = null)
        {
            ScriptedPlayer session = new();
            CollisionWorld floor = Floor(wall);
            Arcs = new WorldArcs(session.Raid.State.Replication, session.Raid.Imports, TestGameData.Raid.ArcMovement, floor, TestGameData.Raid.ArcDamage, 0,
                TestGameData.Raid.ArcAwareness)
            {
                Players = () => Players,
                GroundData = new ArcGroundData(TestGameData.Raid.ArcGround, null),
                Flames = TestGameData.Raid.ArcFlames,
                FlameLanded = _ => Landed++,
            };
            Arc = Arcs.Spawn(Structs.Game.Enemies.Arcs.Fireball, s_place, default)!;
        }

        public WorldArcs Arcs { get; }

        public WorldArc Arc { get; }

        public List<ArcSensedPlayer> Players { get; } = [];

        public int Landed { get; private set; }

        public ArcPose Pose => Arcs.Pose(Arc);

        public IReadOnlyList<ArcAnimation> Animations => ArcAnimations.Read(Arcs.State(Arc)[FireballArc.AnimationsSlot].Value).Animations;

        public void Fight() => Assert.True(Arcs.ForceAlertness(Arc, new ArcForcedAlertness(ArcAiState.Combat, Target)));

        public void Player(Vector3D feet) =>
            Players.Add(new ArcSensedPlayer(Target, feet, default, CharacterStance.Stand, false, LocoMode.Still, null) { Status = PlayerStateStatus.Alive });

        public IEnumerable<CapabilityStatePath> States() =>
            Arcs.FireLog(Arc).Since(0).OfType<ArcCapabilityStatesMessage>().SelectMany(message => message.States.Select(state => state.State));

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

        private static CollisionWorld Floor(double? wall)
        {
            MapCollisionBuilder builder = SyntheticMaps.Builder();
            int cell = builder.AddCell("/Game/Cell", []);
            builder.AddPlacement(builder.AddBody(SyntheticMaps.Body("/Game/Test/SM_Floor.SM_Floor", boxes: [SyntheticMaps.Box(new Vector3(20000, 20000, 10))])), cell,
                SyntheticMaps.At(s_place.X, s_place.Y, FloorHeight - 10), CollisionChannelMask.Of(GameCollisionChannels.Minion));
            if (wall is { } x)
            {
                builder.AddPlacement(builder.AddBody(SyntheticMaps.Body("/Game/Test/SM_Wall.SM_Wall", boxes: [SyntheticMaps.Box(new Vector3(10, 20000, 1000))])), cell,
                    SyntheticMaps.At(x, s_place.Y, FloorHeight),
                    CollisionChannelMask.Of(GameCollisionChannels.Minion) | CollisionChannelMask.Of(GameCollisionChannels.AiTraceProjectile));
            }

            return new CollisionWorld(builder.Build());
        }
    }
}
