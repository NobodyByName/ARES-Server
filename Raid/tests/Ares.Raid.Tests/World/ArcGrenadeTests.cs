using System.Numerics;
using Ares.Common.GameData;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.Tests.World;

/// <summary>A mortar's shell that bursts into grenades, fired by the ARC of <see cref="ArcMortarTests"/>.</summary>
public sealed class ArcGrenadeTests
{
    private const double Step = 1.0 / 30;

    /// <summary>A mortar whose shells burst into eight grenades.</summary>
    internal static ArcMortar Mortar => ArcMortarAimTests.Mortar with
    {
        Scatter = new ArcScatter(0.2, 7, 1000, 8, 500, 4, 20, 10,
            new ArcGrenade(ArcMortarTests.Weapon(ArcMortarAimTests.Mortar).Ability.ProjectileClass, 2.5, 3, 0.75, new Vector3D(0, 0, 1000), 0.2, 1, 0, 0)),
    };

    [Fact]
    public void Its_shell_bursts_on_its_way_into_grenades_that_fly_on_around_it()
    {
        ArcMortarTests.Fight fight = new(Mortar);
        WorldMissile shell = fight.Fired(15);
        fight.Until(() => shell.EndedAt is not null, 10);

        Assert.Equal((MissileEnding.Burst, false, MissileKind.Body), (shell.Ending, shell.Exploded, shell.Kind));
        Assert.True(shell.EndedAt - shell.FiredAt >= Mortar.Scatter!.MinSeconds);
        Assert.Empty(fight.Landed);
        WorldMissile[] grenades = Grenades(fight);
        Assert.Equal(8, grenades.Length);
        Assert.All(grenades, grenade => Assert.Equal(10, ArcRoutes.Distance(shell.Location, grenade.Muzzle), 0.1));

        // The first flies on the way the shell did, the others 4 to 20 degrees off it, all as fast.
        Vector3 ahead = Vector3.Normalize(grenades[0].InitialVelocity);
        Assert.All(grenades, grenade => Assert.Equal(grenades[0].InitialVelocity.Length(), grenade.InitialVelocity.Length(), 1.0));
        Assert.All(grenades[1..], grenade => Assert.InRange(Math.Acos(Vector3.Dot(ahead, Vector3.Normalize(grenade.InitialVelocity))) * 180 / Math.PI, 3.9, 20.1));
    }

    [Fact]
    public void A_grenade_waits_after_its_first_touch_then_hops_and_explodes()
    {
        ArcMortarTests.Fight fight = new(Mortar);
        fight.Fired(15);
        fight.Until(() => Grenades(fight).Length > 0, 10);
        WorldMissile grenade = Grenades(fight)[0];

        // Only a touch lets it fall slower than before, and that touch may throw it back up within the same step.
        double falling = double.PositiveInfinity;
        fight.Until(
            () =>
            {
                bool touches = grenade.Velocity.Z > falling;
                falling = grenade.Velocity.Z;
                return touches;
            },
            10);
        double touched = fight.Now;
        fight.Until(() => grenade.Hopped, 5);
        double hopped = fight.Now;
        Assert.InRange(hopped - touched, 2.5 - Step, 3.25 + (3 * Step));
        fight.Until(() => grenade.EndedAt is not null, 2);

        Assert.True(grenade.Exploded);
        Assert.InRange(grenade.EndedAt!.Value - hopped, 0.5 - (2 * Step), 0.5 + (2 * Step));
        Assert.True(grenade.Location.Z > 700, $"it was {grenade.Location.Z - 500:0} cm up");
    }

    [Fact]
    public void A_shell_that_meets_something_before_its_time_bursts_there()
    {
        ArcMortarTests.Fight fight = new(Mortar);
        Vector3D above = fight.Arcs.Pose(fight.Arc).Location with { Z = 1000 };
        Vector3 velocity = new(0, 0, -4000);
        ArcBulletImpact floor = new(above with { Z = 500 }, new Vector3(0, 0, 1), new Vector3(0, 0, -1), 0.125);
        WorldMissile shell = fight.Arcs.LaunchMissile(fight.Arc, ArcMortarTests.Weapon(Mortar), above, velocity, fight.Now,
            new ArcBulletFlight(above, velocity, 10000, 0, floor, TestGameData.Arc(Arcs.Rocketeer).Profile.Shooting!), above with { Z = -100000 });
        fight.Until(() => shell.EndedAt is not null, 1);

        Assert.Equal(MissileEnding.Burst, shell.Ending);
        Assert.InRange(shell.EndedAt!.Value - shell.FiredAt, 0.12, 0.13);
        WorldMissile[] grenades = Grenades(fight);
        Assert.Equal(8, grenades.Length);
        Assert.All(grenades, grenade => Assert.True(grenade.Muzzle.Z > 510));
        fight.Until(() => false, 1, required: false);
        Assert.All(grenades, grenade => Assert.InRange(grenade.Location.Z, 505, 2000));
    }

    [Fact]
    public void An_arc_whose_profile_does_not_tell_how_its_grenades_bounce_does_not_fire_them()
    {
        ArcWeapon mortar = ArcMortarTests.Weapon(Mortar);
        ArcBuild rocketeer = TestGameData.Arc(Arcs.Rocketeer).Armed(Arcs.Rocketeer, [mortar]);

        Assert.Null(rocketeer.Weapon);
        Assert.Equal(mortar, rocketeer.UnknownWeapon);
    }

    [Theory]
    [InlineData(0, -400, 0.5, 0.0, 300, 200)]
    [InlineData(0, -400, 0.5, 0.2, 180, 200)]
    [InlineData(100, -400, 0, 1, 0, 0)]
    public void A_surface_throws_a_ball_back_and_slows_it_along_itself(double y, double down, double bounciness, double friction, double along, double back)
    {
        Vector3D after = BouncingBall.Bounced(new Vector3D(y > 0 ? 0 : 300, y, down), new Vector3(0, 0, 1), bounciness, friction);

        Assert.Equal((along, 0.0, back), (Math.Round(after.X, 6), Math.Round(after.Y, 6), Math.Round(after.Z, 6)));
    }

    private static WorldMissile[] Grenades(ArcMortarTests.Fight fight) => [.. fight.Arcs.Missiles.Where(missile => missile.IsGrenade)];
}
