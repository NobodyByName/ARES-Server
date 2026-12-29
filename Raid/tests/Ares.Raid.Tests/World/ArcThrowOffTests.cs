using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.Tests.World;

/// <summary>ARCs that throw players off who stand on them, through the raid's ARCs.</summary>
public sealed class ArcThrowOffTests
{
    // The states of a time it throws someone off.
    private static readonly CapabilityStatePath[] s_states =
    [
        ArcThrowOff.States.WindUp, ArcThrowOff.States.Ready, ArcThrowOff.States.Active, ArcThrowOff.States.Success, ArcThrowOff.States.Ending, ArcThrowOff.States.WindDown,
    ];

    [Theory]
    [InlineData("bully", 120)]
    [InlineData("skulker", 15)]
    public void Someone_who_stands_on_it_for_long_enough_is_pushed_off(string arc, double seconds)
    {
        Ride ride = new(Arcs.Find(arc)!);
        ride.Run(seconds - 1);
        Assert.Empty(ride.Thrown);
        ride.Until(() => ride.Thrown.Count > 0, 3);
        ArcThrowLanding thrown = Assert.Single(ride.Thrown);
        Assert.Equal((Ride.Target, ForceMagnitude.Heavy), (thrown.Target, thrown.Push.Strength));

        // Half ahead, half away from its middle, and hardly up.
        double yaw = ride.Pose.Yaw;
        Double3 away = (Ride.Aside with { Z = Ride.Aside.Z * 0.1 }).Normalized();
        Double3 expected = (new Double3(Math.Cos(yaw), Math.Sin(yaw), 0) + away).Normalized();
        Assert.InRange(ArcHoverMath.Angle(expected, Double3.From(thrown.Push.Direction).Normalized()), 0, 5);

        // While they stay it winds down and throws them again, without waiting that long once more.
        ride.Until(() => ride.Thrown.Count == 2, 5);
        Assert.Equal([.. s_states, s_states[^1], ArcThrowOff.States.Idle, .. s_states[..3]], ride.States);
    }

    [Theory]
    [InlineData("bully", 80)]
    [InlineData("skulker", 1)]
    public void Someone_who_hurts_it_enough_from_up_there_is_pushed_off_at_once(string arc, double damage)
    {
        Ride ride = new(Arcs.Find(arc)!);
        ride.Run(3);

        // What someone else does to it does not count.
        ride.Hurt(damage, Ride.Pawn + 1);
        ride.Run(3);
        Assert.Empty(ride.Thrown);
        ride.Hurt(damage, Ride.Pawn);
        ride.Until(() => ride.Thrown.Count > 0, 2);
    }

    [Theory]
    [InlineData("bastion")]
    [InlineData("bombardier")]
    public void One_that_shakes_its_head_flings_everyone_on_it_to_its_right_as_the_head_comes_back(string arc)
    {
        // Only while it fights.
        Ride ride = new(Arcs.Find(arc)!);
        ride.Hold(ArcAiState.Idle, 0);
        ride.Run(20);
        Assert.Empty(ride.States);
        ride.Hold(ArcAiState.Combat, Ride.Target);
        ride.Until(() => ride.States.Contains(ArcThrowOff.States.Active), 3);
        double at = ride.Now;
        double furthest = 0;
        ride.Until(() =>
        {
            furthest = Math.Max(furthest, ride.Lean);
            return ride.Thrown.Count > 0;
        }, 2);
        Assert.InRange(ride.Now - at, 1.45, 1.55);
        Assert.InRange(furthest, 24, 26);
        Assert.InRange(ride.Lean, -5, 5);

        Push push = Assert.Single(ride.Thrown).Push;
        Assert.Equal((true, 500.0), (push.Throws, push.Direction.Z));
        Assert.Equal(500 * Math.Sqrt(2), push.Speed, 3);
        Assert.Equal(-Math.Sin(ride.Pose.Yaw) * 500, push.Direction.X, 3);
        Assert.Equal(Math.Cos(ride.Pose.Yaw) * 500, push.Direction.Y, 3);

        // The head goes on to the other side and is level again when the shake is over.
        double other = 0;
        ride.Says = false;
        ride.Until(() =>
        {
            other = Math.Min(other, ride.Lean);
            return ride.Now - at > 2.6;
        }, 2);
        Assert.InRange(other, -26, -24);
        Assert.InRange(ride.Lean, -0.01, 0.01);
        ride.Until(() => ride.States[^1] == ArcThrowOff.States.Idle, 3);
    }

    [Fact]
    public void Whoever_gets_off_before_the_head_shakes_is_left_alone()
    {
        Ride ride = new(Arcs.Bastion);
        ride.Hold(ArcAiState.Combat, Ride.Target);
        ride.Until(() => ride.States.Contains(ArcThrowOff.States.Active), 9);
        ride.Says = false;
        double furthest = 0;
        ride.Until(() =>
        {
            furthest = Math.Max(furthest, ride.Lean);
            return ride.States[^1] == ArcThrowOff.States.Idle;
        }, 4);
        Assert.Empty(ride.Thrown);
        Assert.InRange(furthest, 0, 0.01);
    }

    [Fact]
    public void A_Bastion_does_not_start_to_shake_while_its_gun_cools_down()
    {
        Ride ride = new(Arcs.Bastion) { Prey = 2500 };
        ride.Hold(ArcAiState.Combat, Ride.PreyTarget);
        bool cooling = false;
        (int starts, int cooled) = (0, 0);
        ride.Until(() =>
        {
            foreach ((byte capability, CapabilityStatePath state) in ride.Latest)
            {
                cooled += capability == BastionGun.CapabilityId && state == BastionGun.States.Cooldown ? 1 : 0;
                cooling = capability == BastionGun.CapabilityId ? state == BastionGun.States.Cooldown : cooling;
                starts += state == ArcThrowOff.States.WindUp ? 1 : 0;
                Assert.False(cooling && state == ArcThrowOff.States.WindUp);
            }

            return false;
        }, 90, required: false);
        Assert.InRange(cooled, 5, int.MaxValue);
        Assert.InRange(starts, 8, int.MaxValue);
    }

    [Theory]
    [InlineData(400, 0, true)]
    [InlineData(100, -300, true)]
    [InlineData(100, 0, false)]
    [InlineData(100, 600, true)]
    public void Someone_beside_or_far_above_or_under_it_or_on_the_level_is_left_alone(double aside, double up, bool says)
    {
        Ride ride = new(Arcs.Bully) { Place = new Double3(aside, 0, 100 + up), Says = says };
        ride.Run(125);
        Assert.Empty(ride.Thrown);
    }

    [Fact]
    public void Someone_who_gets_off_for_a_while_starts_anew()
    {
        Ride ride = new(Arcs.Skulker);
        ride.Run(10);
        ride.Says = false;
        ride.Run(1);
        ride.Says = true;

        // A moment off it changes nothing.
        ride.Until(() => ride.Thrown.Count > 0, 6);
        ride.Says = false;
        ride.Run(4);
        ride.Says = true;
        ride.Run(14);
        Assert.Single(ride.Thrown);
        ride.Until(() => ride.Thrown.Count == 2, 3);
    }

    [Fact]
    public void Someone_who_hurts_it_after_getting_off_or_is_down_starts_nothing()
    {
        Ride ride = new(Arcs.Skulker);
        ride.Run(3);
        ride.Says = false;
        ride.Run(0.5);
        ride.Hurt(1, Ride.Pawn);
        ride.Run(5);
        Assert.Empty(ride.States);

        ride.Says = true;
        ride.Status = PlayerStateStatus.Dbno;
        ride.Run(20);
        Assert.Empty(ride.States);
    }

    [Fact]
    public void One_that_an_operator_lifts_carries_its_players()
    {
        Ride ride = new(Arcs.Skulker);
        ride.Run(1);
        Assert.NotNull(ride.Raid.Lift(ride.Arc, new ArcLiftOrder(500, 500, 0), ride.Now));
        ride.Run(30);
        Assert.Empty(ride.Thrown);
    }

    /// <summary>An ARC on a floor with a player who goes along with it, the raid clock advanced a frame at a time.</summary>
    private sealed class Ride
    {
        public const ulong Target = 0x5151;
        public const ulong PreyTarget = 0x5252;
        public const uint Pawn = 7;

        private const double Step = 1.0 / 30;

        private readonly List<CapabilityStatePath> _states = [];

        // What points up while the head is level, in its own space.
        private readonly Double3 _upOfHead;
        private double _hurt;
        private long _logged;
        private int _frame;

        public Ride(ArcClass type)
        {
            Raid = new ArcYard
            {
                Collision = WalkerYard.Floor(),
                Players = () => Arc is null ? [] : Prey is { } ahead ? [Rider(), Ahead(ahead)] : [Rider()],
                ThrowLanded = Thrown.Add,
                Damaged = damage => _hurt += damage.FrameDamage,
            }.Build();
            Arc = Raid.Spawn(type, WalkerYard.Place, default)!;
            _upOfHead = type.HeadPartId is null ? default : ArcHoverMath.RotateInverse(Head(), ArcHoverMath.Up);
        }

        // Where the player is from its middle.
        public static Double3 Aside { get; } = new(40, 60, 60);

        public WorldArcs Raid { get; }

        public WorldArc Arc { get; }

        public Double3 Place { get; init; } = Aside;

        // How far ahead of where it started another player stands; null for none.
        public double? Prey { get; init; }

        // The capabilities that changed their state in the latest frame, and to what.
        public IReadOnlyList<(byte Capability, CapabilityStatePath State)> Latest { get; private set; } = [];

        // How far the head clients see leans to its left, in degrees.
        public double Lean
        {
            get
            {
                Double3 up = ArcHoverMath.Rotate(Head(), _upOfHead);
                return Math.Asin(Double3.Dot(up, new Double3(Math.Sin(Pose.Yaw), -Math.Cos(Pose.Yaw), 0))) * 180 / Math.PI;
            }
        }

        // Whether the player's client says that they stand on something that can move.
        public bool Says { get; set; } = true;

        public PlayerStateStatus Status { get; set; } = PlayerStateStatus.Alive;

        public List<ArcThrowLanding> Thrown { get; } = [];

        // The states of the capability it throws them off with.
        public IReadOnlyList<CapabilityStatePath> States => _states;

        public double Now => _frame * Step;

        public ArcPose Pose => Raid.Pose(Arc);

        // Holds it at an alertness, whatever it senses.
        public void Hold(int alertness, ulong target) => Assert.True(Raid.ForceAlertness(Arc, new ArcForcedAlertness(alertness, target)));

        public void Run(double seconds) => Until(() => false, seconds, required: false);

        public void Until(Func<bool> done, double seconds, bool required = true)
        {
            for (int end = _frame + (int)Math.Round(seconds / Step); _frame < end;)
            {
                _frame++;
                Raid.Advance(Now);
                ArcFireLog log = Raid.FireLog(Arc);
                Latest = [.. log.Since(_logged).OfType<ArcCapabilityStatesMessage>().SelectMany(message => message.States).Select(state => (state.CapabilityId, state.State))];
                _states.AddRange(Latest.Where(state => state.Capability == Arc.Class.ThrowOff!.CapabilityId).Select(state => state.State));
                _logged = log.End;
                if (done())
                {
                    return;
                }
            }

            Assert.False(required, $"not reached within {seconds} s, states {string.Join(", ", States)}");
        }

        // Someone shoots its frame until that lost as much health as given.
        public void Hurt(double damage, uint pawn)
        {
            _hurt = 0;
            string bone = Raid.Health(Arc)!.Model.Parts[Arc.Class.ThrowOff!.PartId].Bone;
            for (int shot = 0; shot < 100 && _hurt < damage; shot++)
            {
                Raid.Shoot(Arc, bone, ArcDamageSamples.FerroI, 100, Pose.Location, pawn);
            }

            Assert.InRange(_hurt, damage, double.PositiveInfinity);
        }

        // How its head is turned, as clients see it.
        private Quaternion Head()
        {
            ArcPartPose head = ArcPartPoses.FromValue(Raid.State(Arc)[Arc.Class.PartPosesSlot!.Value].Value).Parts.Single(part => part.PartId == Arc.Class.HeadPartId);
            (double x, double y, double z, double w) = PendulumRotations.Components(head.Rotation, ArcPartPoses.RotationField);
            return new Quaternion(x, y, z, w);
        }

        private static ArcSensedPlayer Ahead(double distance) =>
            new(PreyTarget, new Vector3D(WalkerYard.Place.X + distance, WalkerYard.Place.Y, WalkerYard.FloorHeight + 90), default, CharacterStance.Stand, false, LocoMode.Still, null)
            {
                Status = PlayerStateStatus.Alive,
                Pawn = Pawn + 1,
            };

        private ArcSensedPlayer Rider() =>
            new(Target, (Double3.From(Pose.Location) + Place).ToVector3D(), Pose.Velocity, CharacterStance.Stand, false, LocoMode.Still, null)
            {
                Status = Status,
                OnMovingObject = Says,
                Pawn = Pawn,
            };
    }
}
