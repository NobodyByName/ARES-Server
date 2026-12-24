using Ares.Common.Game.Enemies;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.Tests.World;

/// <summary>A Bully on a floor among scripted players, through the raid's ARCs.</summary>
public sealed class BullyTests
{
    [Fact]
    public void It_runs_up_to_a_player_who_is_too_far_away_to_fire_at()
    {
        WalkerYard yard = Yard();
        yard.Run(1);
        yard.Player(18000);
        yard.Fight();
        yard.Run(2);
        double from = yard.Pose.Location.X;
        yard.Run(1);
        double ran = yard.Pose.Location.X - from;
        Assert.InRange(ran, 1300, 1750);
        yard.Until(() => Shells(yard) == 1, 10);
        Assert.InRange(yard.Distance(18000), 2500, 12200);
    }

    [Fact]
    public void Its_feet_stay_where_its_legs_reach_while_it_runs()
    {
        ArcBuild build = Built();
        ArcStride stride = new((ArcWalkingProfile)build.Profile.Movement!, build.Walker!, null);
        stride.Place(default, 0);
        double worst = 0;
        for (int step = 0; step < 300; step++)
        {
            double speed = step < 150 ? 350 : 1700;
            stride.Step(ArcWalking.StepSeconds, new ArcStrideOrder(stride.Ground + new Double3(1000, 0, 0), speed, 100000, null));
            for (int leg = 0; leg < stride.Legs.Count; leg++)
            {
                worst = Math.Max(worst, stride.Stands(leg) ? stride.Misses(leg) : 0);
            }
        }

        Assert.InRange(stride.Velocity.X, 1600, 1750);
        Assert.InRange(worst, 0, 20);
    }

    [Fact]
    public void Its_head_sits_at_the_end_of_its_neck()
    {
        ArcBuild build = Built();
        ArcHead head = new(((ArcWalkingProfile)build.Profile.Movement!).Head!, build.Walker!, 90);
        Double3 place = head.Place(default, Quaternion.Identity).Location;
        Assert.InRange(place.X, 2, 3);
        Assert.InRange(place.Y, -0.5, 0.5);
        Assert.InRange(place.Z, 32.5, 33.5);

        // What the head carries turns with it: a quarter turn puts what was ahead of the head on its right.
        (Double3 whole, Quaternion turned) = head.Carried(default, Quaternion.Identity);
        Double3 muzzle = whole + ArcHoverMath.Rotate(turned, place + new Double3(100, 0, 0));
        Assert.InRange(muzzle.X - place.X, -1, 1);
        Assert.InRange(muzzle.Y - place.Y, 99, 101);
    }

    [Fact]
    public void Its_shell_bursts_into_grenades_that_go_off_around_the_player()
    {
        WalkerYard yard = Yard();
        yard.Run(1);
        yard.Player(6000);
        yard.Fight();
        yard.Until(() => Shells(yard) == 1, 10);
        double first = yard.Now;
        yard.Until(() => yard.Arcs.Missiles.Count(missile => missile.EndedAt is null) >= 8, 6);
        yard.Until(() => yard.Blasts.Count > 0, 8);
        Assert.Equal(WalkerYard.Target, yard.Blasts[0].Player.Target);

        // A second and a half of wind-up, and six seconds between shells.
        yard.Until(() => Shells(yard) == 2, 15);
        Assert.InRange(yard.Now - first, 7, 9);
    }

    [Fact]
    public void It_lobs_nothing_at_someone_who_is_too_near()
    {
        WalkerYard yard = Yard();
        yard.Run(1);
        yard.Player(2000);
        yard.Fight();
        yard.Run(10);
        Assert.Equal(0, Shells(yard));
    }

    [Fact]
    public void Its_shotgun_hits_a_player_near_it_with_a_few_of_its_pellets()
    {
        WalkerYard yard = Shooting(1500);
        yard.Until(() => Shots(yard) == 1, 10);
        yard.Run(1.5);

        // Two or three by the distance, and one more at most; some of the rest may still fly into them by chance.
        Assert.InRange(yard.Bullets.Count, 2, 5);
        Assert.All(yard.Bullets, hit => Assert.Equal((WalkerYard.Target, 15.0), (hit.Target, hit.Weapon.Damage.Amount)));
        Assert.Equal(0, Shells(yard));

        // It fires again once it has cooled down, for as long as they stay.
        yard.Until(() => Shots(yard) == 3, 10);
    }

    [Theory]
    [InlineData(3400)]
    [InlineData(6000)]
    public void Its_shotgun_leaves_a_player_farther_away_to_the_launcher(double ahead)
    {
        WalkerYard yard = Shooting(ahead);
        yard.Until(() => Shells(yard) == 1, 10);
        Assert.Equal(0, Shots(yard));
    }

    [Fact]
    public void Its_shotgun_does_not_reach_a_player_behind_a_wall()
    {
        WalkerYard yard = new(Arcs.Bully, shutIn: false, (WalkerYard.Place with { X = WalkerYard.Place.X + 1000 }, new System.Numerics.Vector3(50, 2000, 1000)));
        yard.Run(1);
        yard.Player(1500);
        yard.Fight();
        yard.Run(8);
        Assert.Empty(yard.Bullets);
    }

    private static WalkerYard Shooting(double ahead)
    {
        WalkerYard yard = Yard();
        yard.Run(1);
        yard.Player(ahead);
        yard.Fight();
        return yard;
    }

    private static int Shots(WalkerYard yard) => yard.States().Count(state => state == Arcs.Bully.Shotgun!.States.Active);

    private static int Shells(WalkerYard yard) => yard.States().Count(state => state == BullyLauncher.States.Shot);

    private static ArcBuild Built()
    {
        Assert.SkipWhen(TestGameData.Arc(Arcs.Bully).Walker is null, "The game data was extracted before it had the Bully");
        return TestGameData.Arc(Arcs.Bully);
    }

    private static WalkerYard Yard() => new(Arcs.Bully, shutIn: false);
}
