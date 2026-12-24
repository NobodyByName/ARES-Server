using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World;

/// <summary>The way of a missile that finds its target by itself, over a wide floor, to a target 90 m away that does not stand still.</summary>
public sealed class ArcHomingFlightTests
{
    private const double Step = 1.0 / 30;
    private const ulong Target = 77;

    // How fast the target runs aside, in centimetres per second.
    private const double Running = 1000;

    private static readonly ArcTargetBody s_body = new(100, 35, 90);
    private static readonly Vector3D s_stood = WalkerYard.Place with { X = WalkerYard.Place.X + 9000, Z = WalkerYard.FloorHeight };

    // Up, and tilted toward the target as the Matriarch's are.
    private static readonly Vector3D s_up = new(Math.Sin(25 * Math.PI / 180), 0, Math.Cos(25 * Math.PI / 180));

    /// <summary>How the missiles of the Matriarch fly.</summary>
    internal static ArcHoming Homing { get; } = new([], 25, 5, true, 15000, 500, 0.2, 10000, 8000, 1200, 1200, 1);

    [Fact]
    public void It_hits_a_target_that_ran_on_while_it_climbed()
    {
        ArcHomingFlight flight = Launch();
        ArcSensedPlayer player = Player();
        MissileEnd end = Fly(flight, () => player = flight.Locked ? player : Ran(player));

        Assert.Equal(MissileEnding.Exploded, end.Ending);
        Assert.InRange(player.Location.Y - s_stood.Y, 1000, 5000);
        Assert.InRange(ArcRoutes.Distance(end.Point, player.Location with { Z = player.Location.Z + s_body.MiddleHeight }), 0, s_body.HalfHeight + 1);
    }

    [Fact]
    public void A_target_that_jumps_aside_at_the_last_moment_escapes_it()
    {
        ArcHomingFlight flight = Launch();
        ArcSensedPlayer player = Player();
        MissileEnd end = Fly(flight, () => player = ArcRoutes.Distance(flight.Location, s_stood) < 5000 ? player with { Location = s_stood with { Y = s_stood.Y + 3000 } } : player);

        Assert.Equal(s_stood.Y + 3000, player.Location.Y);
        CameDownAt(s_stood, end);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void It_comes_down_where_its_target_went_down_and_not_where_they_crawl_or_are_carried(bool locked)
    {
        ArcHomingFlight flight = Launch();
        ArcSensedPlayer player = Player();
        Vector3D? wentDown = null;
        double clock = 0;
        MissileEnd end = Fly(flight, () =>
        {
            clock += Step;
            if (wentDown is not null || !(locked ? flight.Locked : clock > 1))
            {
                return player = Ran(player);
            }

            Assert.Equal(locked, flight.Locked);
            wentDown = player.Location;
            return player = Ran(player with { Status = PlayerStateStatus.Dbno });
        });

        Assert.InRange(wentDown!.Value.Y - s_stood.Y, 900, 5000);
        Assert.True(player.Location.Y > wentDown.Value.Y + 1000);
        CameDownAt(wentDown.Value, end);
    }

    // It comes in low, so it reaches the floor a little behind the place it goes for.
    private static void CameDownAt(Vector3D place, MissileEnd end)
    {
        Assert.Equal(MissileEnding.Exploded, end.Ending);
        Assert.InRange(end.Point.Y - place.Y, -100, 100);
        Assert.InRange(end.Point.X - place.X, -100, 600);
        Assert.Equal(WalkerYard.FloorHeight, end.Point.Z, 1);
    }

    private static ArcHomingFlight Launch() => new(Homing, 2000, 2, s_body, WalkerYard.Place with { Z = WalkerYard.FloorHeight + 800 }, s_up, Target,
        s_stood with { Z = s_stood.Z + s_body.MiddleHeight }, WalkerYard.Floor());

    private static ArcSensedPlayer Player() => new(Target, s_stood, default, CharacterStance.Stand, false, LocoMode.Still, null) { Status = PlayerStateStatus.Alive };

    private static ArcSensedPlayer Ran(ArcSensedPlayer player) => player with { Location = player.Location with { Y = player.Location.Y + (Running * Step) } };

    // Flies until the missile ends. The target moves before each step.
    private static MissileEnd Fly(ArcHomingFlight flight, Func<ArcSensedPlayer> move)
    {
        MissileEnd? end = null;
        for (int frame = 1; end is null; frame++)
        {
            end = flight.Advance(frame * Step, [move()]);
        }

        return end.Value;
    }
}
