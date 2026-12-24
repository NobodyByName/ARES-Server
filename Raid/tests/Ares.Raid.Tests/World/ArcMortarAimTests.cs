using System.Numerics;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.World;
using Quaternion = Ares.Structs.Core.Geometry.Quaternion;

namespace Ares.Raid.Tests.World;

/// <summary>How a mortar finds the way of its shell.</summary>
public sealed class ArcMortarAimTests
{
    private const double Gravity = 980 * 3;

    private static readonly Vector3D s_muzzle = new(0, 0, 500);
    private static readonly Vector3D s_target = new(4000, 0, 0);

    /// <summary>A made-up mortar.</summary>
    internal static ArcMortar Mortar { get; } = new(new BlastArea("/Game/Test/TT_Blast.TT_Blast_C", 350, [], false), false, 5, [35, 25, 50, 75, 10, 85], 85, true, 5, true, false);

    private static ArcProjectileAbility Ability { get; } =
        new("/Game/Test/GA_Mortar.GA_Mortar_C", "/Game/Test/BP_Shell.BP_Shell_C", [], 30000, 30, 3, true, 1, false, 14, 0, "Muzzle");

    [Fact]
    public void A_shell_leaves_at_the_first_angle_and_comes_down_at_the_target()
    {
        ArcMortarShot shot = ArcMortarAim.Solve(Mortar, Ability, s_muzzle, s_target, null)!.Value;

        Assert.Equal(35, Degrees(shot.Velocity), 6);
        Assert.Equal(s_muzzle, shot.Muzzle);
        Assert.InRange(ArcRoutes.Distance(s_target, At(shot, shot.Seconds)), 0, 0.01);
    }

    [Fact]
    public void A_target_higher_up_raises_the_shot_by_as_much()
    {
        Vector3D above = new(4000, 0, 4500);
        Assert.Equal(80, Degrees(ArcMortarAim.Solve(Mortar, Ability, s_muzzle, above, null)!.Value.Velocity), 6);
        Assert.Equal(50, Degrees(ArcMortarAim.Solve(Mortar with { RaisesForHeight = false }, Ability, s_muzzle, above, null)!.Value.Velocity), 6);
    }

    [Fact]
    public void A_shell_starts_in_front_of_the_muzzle_along_its_way()
    {
        ArcMortarShot shot = ArcMortarAim.Solve(Mortar, Ability with { SpawnLocationOutOffset = 100 }, s_muzzle, s_target, null)!.Value;

        Assert.Equal(100, ArcRoutes.Distance(s_muzzle, shot.Muzzle), 6);
        Assert.InRange(ArcRoutes.Distance(s_target, At(shot, shot.Seconds)), 0, 0.01);
    }

    [Fact]
    public void A_target_beyond_its_fastest_shell_is_out_of_reach() =>
        Assert.Null(ArcMortarAim.Solve(Mortar, Ability with { MuzzleSpeed = 2000 }, s_muzzle, s_target, null));

    [Fact]
    public void A_wall_in_the_way_makes_it_fire_steeper_and_a_roof_keeps_it_from_firing()
    {
        // Halfway, a shell is about ten and a half metres up at 35 degrees and fifteen at 50.
        CollisionWorld wall = World((new Vector3(10, 2000, 1250), new Vector3D(2000, 0, 0)));
        Assert.Equal(50, Degrees(ArcMortarAim.Solve(Mortar, Ability, s_muzzle, s_target, wall)!.Value.Velocity), 6);

        CollisionWorld roof = World((new Vector3(1000, 1000, 10), s_target with { Z = 300 }), (new Vector3(10, 1000, 200), new Vector3D(3000, 0, 100)));
        Assert.Null(ArcMortarAim.Solve(Mortar, Ability, s_muzzle, s_target, roof));
        Assert.NotNull(ArcMortarAim.Solve(Mortar with { Traces = 0 }, Ability, s_muzzle, s_target, roof));
    }

    [Fact]
    public void A_shell_that_comes_down_near_the_target_is_as_good()
    {
        CollisionWorld step = World((new Vector3(100, 2000, 200), new Vector3D(3700, 0, -170)));
        Assert.Equal(35, Degrees(ArcMortarAim.Solve(Mortar, Ability, s_muzzle, s_target, step)!.Value.Velocity), 6);
    }

    [Fact]
    public void A_moving_target_is_led_by_the_time_the_shell_flies()
    {
        Vector3D running = new(0, 500, 0);
        ArcMortarShot still = ArcMortarAim.Solve(Mortar, Ability, s_muzzle, s_target, null)!.Value;
        ArcMortarShot led = ArcMortarAim.Lead(Mortar, Ability with { PredictionWeight = 0.5 }, s_muzzle, s_target, running, null)!.Value;

        Assert.InRange(ArcRoutes.Distance(s_target with { Y = 250 * still.Seconds }, At(led, led.Seconds)), 0, 0.01);
        Assert.Equal(still, ArcMortarAim.Lead(Mortar, Ability, s_muzzle, s_target, null, null));
    }

    [Fact]
    public void A_shot_too_far_from_where_the_gun_points_keeps_its_pitch_and_speed_and_turns_sideways_to_the_gun()
    {
        Vector3D ahead = new(1, 0, 0);
        Vector3D velocity = Way(10, 50);

        // The shot is 50.7 degrees away from the gun; of its 10 degrees to the side it keeps what 20 of those are.
        Vector3D turned = ArcMortarAim.Within(velocity, ahead, 20);

        Assert.Equal((3.5306, 50.0), (Math.Round(Yaw(turned), 4), Math.Round(Degrees(turned), 6)));
        Assert.Equal(1, Math.Sqrt((turned.X * turned.X) + (turned.Y * turned.Y) + (turned.Z * turned.Z)), 9);
        Assert.Equal(-20, Yaw(ArcMortarAim.Within(Way(-45, 0), ahead, 20)), 6);
        Assert.Equal(velocity, ArcMortarAim.Within(velocity, ahead, 51));
        Assert.Equal(velocity, ArcMortarAim.Within(velocity, Way(5, 45), 20));
        Assert.InRange(Yaw(ArcMortarAim.Within(velocity, Way(-60, 45), 20)), -40, -20);
    }

    [Fact]
    public void A_muzzle_points_along_its_socket_in_the_frame_of_the_arc()
    {
        ArcPose pose = new(default, default, Math.PI / 2, 0, false);
        double half = Math.Sqrt(0.5);
        Vector3D ahead = ArcGunnery.MuzzleDirection(pose, new Transform(new Quaternion(0, 0, 0, 1), new Vector3D(100, 0, 0), new Vector3D(1, 1, 1)));
        Vector3D left = ArcGunnery.MuzzleDirection(pose, new Transform(new Quaternion(0, 0, half, half), default, new Vector3D(1, 1, 1)));

        Assert.InRange(ArcRoutes.Distance(new Vector3D(0, 1, 0), ahead), 0, 1e-9);
        Assert.InRange(ArcRoutes.Distance(new Vector3D(-1, 0, 0), left), 0, 1e-9);
    }

    private static Vector3D Way(double yaw, double pitch)
    {
        (double sine, double cosine) = Math.SinCos(yaw * Math.PI / 180);
        double level = Math.Cos(pitch * Math.PI / 180);
        return new Vector3D(cosine * level, sine * level, Math.Sin(pitch * Math.PI / 180));
    }

    private static double Yaw(Vector3D way) => Math.Atan2(way.Y, way.X) * 180 / Math.PI;

    private static double Degrees(Vector3D way) => Math.Atan2(way.Z, Math.Sqrt((way.X * way.X) + (way.Y * way.Y))) * 180 / Math.PI;

    private static Vector3D At(ArcMortarShot shot, double seconds) => new(
        shot.Muzzle.X + (shot.Velocity.X * seconds),
        shot.Muzzle.Y + (shot.Velocity.Y * seconds),
        shot.Muzzle.Z + (shot.Velocity.Z * seconds) - (Gravity * seconds * seconds / 2));

    private static CollisionWorld World(params (Vector3 Half, Vector3D At)[] boxes)
    {
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        for (int box = 0; box < boxes.Length; box++)
        {
            builder.AddPlacement(builder.AddBody(SyntheticMaps.Body($"/Game/Test/SM_Box{box}.SM_Box{box}", boxes: [SyntheticMaps.Box(boxes[box].Half)])), cell,
                SyntheticMaps.At(boxes[box].At.X, boxes[box].At.Y, boxes[box].At.Z), CollisionChannelMask.Of(CollisionChannel.WorldStatic));
        }

        return new CollisionWorld(builder.Build());
    }
}
