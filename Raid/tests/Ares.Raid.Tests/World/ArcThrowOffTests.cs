using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;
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
        Double3 away = new Double3(Ride.Aside.X, Ride.Aside.Y, Ride.Aside.Z * 0.1).Normalized();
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
    [InlineData(400, 0, true)]
    [InlineData(100, -300, true)]
    [InlineData(100, 0, false)]
    public void Someone_beside_or_under_it_or_on_the_level_is_left_alone(double aside, double up, bool says)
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
        public const uint Pawn = 7;

        private const double Step = 1.0 / 30;

        private readonly List<CapabilityStatePath> _states = [];
        private double _hurt;
        private long _logged;
        private int _frame;

        public Ride(ArcClass type)
        {
            Raid = new ArcYard
            {
                Collision = WalkerYard.Floor(),
                Players = () => Arc is null ? [] : [Rider()],
                ThrowLanded = Thrown.Add,
                Damaged = damage => _hurt += damage.FrameDamage,
            }.Build();
            Arc = Raid.Spawn(type, WalkerYard.Place, default)!;
        }

        // Where the player is from its middle.
        public static Double3 Aside { get; } = new(40, 60, 60);

        public WorldArcs Raid { get; }

        public WorldArc Arc { get; }

        public Double3 Place { get; init; } = Aside;

        // Whether the player's client says that they stand on something that can move.
        public bool Says { get; set; } = true;

        public List<ArcThrowLanding> Thrown { get; } = [];

        // The states of the capability it throws them off with.
        public IReadOnlyList<CapabilityStatePath> States => _states;

        public double Now => _frame * Step;

        public ArcPose Pose => Raid.Pose(Arc);

        public void Run(double seconds) => Until(() => false, seconds, required: false);

        public void Until(Func<bool> done, double seconds, bool required = true)
        {
            for (int end = _frame + (int)Math.Round(seconds / Step); _frame < end;)
            {
                _frame++;
                Raid.Advance(Now);
                ArcFireLog log = Raid.FireLog(Arc);
                _states.AddRange(log.Since(_logged).OfType<ArcCapabilityStatesMessage>().SelectMany(message => message.States)
                    .Where(state => state.CapabilityId == Arc.Class.ThrowOff!.CapabilityId).Select(state => state.State));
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

        private ArcSensedPlayer Rider() =>
            new(Target, (Double3.From(Pose.Location) + Place).ToVector3D(), Pose.Velocity, CharacterStance.Stand, false, LocoMode.Still, null)
            {
                Status = PlayerStateStatus.Alive,
                OnMovingObject = Says,
                Pawn = Pawn,
            };
    }
}
