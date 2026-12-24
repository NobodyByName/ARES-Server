using Ares.Common.Game.Enemies;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Navigation;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Physics;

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
        WalkerYard yard = new(Arcs.Bully, shutIn: false, WalkerYard.NeverCharges, (WalkerYard.Place with { X = WalkerYard.Place.X + 1000 }, new System.Numerics.Vector3(50, 2000, 1000)));
        yard.Run(1);
        yard.Player(1500);
        yard.Fight();
        yard.Run(8);
        Assert.Empty(yard.Bullets);
    }

    [Fact]
    public void It_charges_through_a_player_and_burns_and_hits_them_on_the_way()
    {
        WalkerYard yard = Charging();
        yard.Run(1);
        yard.Player(5000);
        yard.Fight();
        yard.Until(() => Charges(yard) == 1, 5);

        // It stood still to wind up, and nobody near it burned yet.
        Assert.InRange(yard.Distance(0), 0, 700);
        Assert.Empty(yard.Burns);
        double started = yard.Now;
        yard.Until(() => yard.Burns.Count > 0, 10);
        Assert.InRange(yard.Distance(5000), 420, 525);
        Assert.Equal((WalkerYard.Target, BurningEffects.BullyCharge.Definition.EffectClass), (yard.Burns[0].Target, yard.Burns[0].Effect));

        // Twenty metres past them, or a little less for a leg or a body it stops at; it is over before its ten seconds are.
        yard.Until(() => Ends(yard) == 1, 12);
        Assert.InRange(yard.Now - started, 3, 10);
        Assert.InRange(yard.Pose.Location.X - WalkerYard.Place.X, 6500, 7800);
        Assert.Contains(yard.Bumps, bump => bump.Target == WalkerYard.Target && bump.Hit.Damage[0].Amount > 5 && bump.Push.Strength is ForceMagnitude.Heavy or ForceMagnitude.VeryHeavy);
    }

    [Fact]
    public void It_lobs_nothing_while_it_charges()
    {
        WalkerYard yard = Charging();
        yard.Run(1);
        yard.Player(6000);
        yard.Fight();
        yard.Until(() => yard.States().Contains(Arcs.Bully.Ram!.States.WindUp), 5);
        int before = Launches(yard);
        yard.Until(() => Ends(yard) == 1, 15);
        Assert.Equal(before, Launches(yard));
        return;

        static int Launches(WalkerYard yard) => yard.States().Count(state => state == BullyLauncher.States.Windup);
    }

    [Fact]
    public void Its_charge_does_not_burn_a_player_behind_a_wall()
    {
        Assert.SkipWhen(TestGameData.Arc(Arcs.Bully).Ram is null, "The game data was extracted before it had the Bully's charge");
        const ulong Shielded = WalkerYard.Target + 1;
        const ulong Exposed = WalkerYard.Target + 2;
        Vector3D place = WalkerYard.Place;
        WalkerYard yard = new(Arcs.Bully, shutIn: false, (new Vector3D(place.X + 3500, place.Y + 400, place.Z), new System.Numerics.Vector3(200, 10, 1000)));
        yard.Run(1);
        yard.Player(5000);
        yard.Players.Add(yard.Players[0] with { Target = Shielded, Location = new Vector3D(place.X + 3500, place.Y + 450, WalkerYard.FloorHeight) });
        yard.Players.Add(yard.Players[0] with { Target = Exposed, Location = new Vector3D(place.X + 3500, place.Y - 450, WalkerYard.FloorHeight) });
        yard.Fight();
        yard.Until(() => Ends(yard) == 1, 20);
        Assert.Contains(yard.Burns, burn => burn.Target == Exposed);
        Assert.DoesNotContain(yard.Burns, burn => burn.Target == Shielded);
    }

    [Fact]
    public void It_shoots_until_it_may_charge_again()
    {
        WalkerYard yard = Charging();
        yard.Run(1);
        yard.Player(6000);
        yard.Fight();
        yard.Until(() => Ends(yard) == 1, 20);
        double over = yard.Now;
        yard.Until(() => Charges(yard) == 2, 40);
        double rest = TestGameData.Arc(Arcs.Bully).Profile.Ram!.RestSeconds;
        Assert.True(yard.Now - over >= rest, $"it charged again after {yard.Now - over} s");
        Assert.NotEqual(0, Shells(yard) + Shots(yard));
    }

    [Theory]
    [InlineData(700)]
    [InlineData(9500)]
    public void It_does_not_charge_at_someone_too_near_or_too_far_away(double ahead)
    {
        WalkerYard yard = Charging();
        yard.Run(1);
        yard.Player(ahead);
        yard.Fight();
        yard.Run(0.5);
        Assert.DoesNotContain(Arcs.Bully.Ram!.States.WindUp, yard.States());
    }

    [Fact]
    public void Someone_near_its_charge_burns_and_no_one_else()
    {
        ScriptedPlayer session = new();
        session.Possess();
        (_, double at) = session.Settle(30, 100);
        Vector3D place = new(0, 0, 300);
        WorldArc arc = session.Raid.Arcs.Spawn(Arcs.Comet, place, default)!;
        ArcBurnLanding near = new(arc, session.Player.AiTarget, BurningEffects.BullyCharge.Definition.EffectClass, place, default);

        session.Raid.ApplyArcBurn(near with { Target = 0xdead });
        session.Raid.ApplyArcBurn(near with { Effect = "/Game/GE_None.GE_None_C" });
        Assert.False(session.Member.Burning.IsBurning);
        session.Raid.ApplyArcBurn(near);
        Assert.Equal(BurningEffects.BullyCharge, Assert.Single(session.Member.Burning.Burns).Effect);
        double before = session.Member.Vitals.Health + session.Member.Vitals.Shield.Health;
        session.Service(at + 1);
        Assert.True(session.Member.Vitals.Health + session.Member.Vitals.Shield.Health < before);
    }

    [Fact]
    public void A_raid_lets_its_charge_burn_and_hit_a_player()
    {
        Assert.SkipWhen(TestGameData.Arc(Arcs.Bully).Ram is null, "The game data was extracted before it had the Bully's charge");
        ScriptedPlayer session = new();
        session.Possess();
        (_, double now) = session.Settle(30, 100);
        Vector3D player = session.Channels.CharacterPosition!.Value;
        IGroundPaths paths = session.Raid.GameData.GroundPaths()[Arcs.Bully.GroundAgent!];
        Vector3D place = Enumerable.Range(0, 72).Select(turn => Math.SinCos(turn * Math.PI / 36))
            .Select(way => new Vector3D(player.X + (way.Cos * 4000), player.Y + (way.Sin * 4000), player.Z)).First(from => LeadsStraight(paths, from, player));
        WorldArc arc = session.Raid.Arcs.Spawn(Arcs.Bully, place with { Z = player.Z + 300 }, default)!;
        Assert.True(session.Raid.Arcs.ForceAlertness(arc, new ArcForcedAlertness(ArcAiState.Combat, session.Player.AiTarget)));
        (bool burned, Push pushed, double lost) = (false, Push.None, 0);
        for (double end = now + 20; now < end && pushed.Strength == ForceMagnitude.None; now += 1.0 / 30)
        {
            double before = Left();
            session.Raid.Tick(now);
            burned |= session.Member.Burning.IsBurning;
            (pushed, lost) = (session.Member.TakePush(), before - Left());
        }

        Assert.True(burned);
        Assert.InRange(pushed.Strength, ForceMagnitude.Heavy, ForceMagnitude.VeryHeavy);
        Assert.True(lost > 5, $"it lost {lost}");
        return;

        double Left() => session.Member.Vitals.Health + session.Member.Vitals.Shield.Health;
    }

    // Whether the ground is open from one place to another.
    private static bool LeadsStraight(IGroundPaths paths, Vector3D from, Vector3D to)
    {
        Vector3D[] way = [from, .. paths.Approach(from, to, 150)];
        return way.Length > 1 && ArcRoutes.Distance(way[^1] with { Z = to.Z }, to) < 150
            && way.Skip(1).Zip(way, (next, last) => ArcRoutes.Distance(next with { Z = last.Z }, last)).Sum() < ArcRoutes.Distance(from, to) * 1.01;
    }

    private static WalkerYard Charging()
    {
        Assert.SkipWhen(TestGameData.Arc(Arcs.Bully).Ram is null, "The game data was extracted before it had the Bully's charge");
        return new WalkerYard(Arcs.Bully, shutIn: false);
    }

    private static int Charges(WalkerYard yard) => yard.States().Count(state => state == Arcs.Bully.Ram!.States.Active);

    private static int Ends(WalkerYard yard) => yard.States().Count(state => state == Arcs.Bully.Ram!.States.WindDown);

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

    // One that only shoots, unless it is about its charge.
    private static WalkerYard Yard() => new(Arcs.Bully, shutIn: false, WalkerYard.NeverCharges);
}
