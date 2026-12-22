using Ares.Raid.World.Inventory;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.Tests.World;

/// <summary>Where the item in hand shoots from and what it points at.</summary>
public sealed class WeaponAimTests
{
    private static readonly Vector3D s_feet = new(1000, 2000, 300);
    private static readonly Vector3D s_barrel = new(60, 20, 140);
    private static readonly Vector3D s_camera = new(-120, 40, 170);

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1.2, 0.3)]
    [InlineData(-2.9, -0.4)]
    public void A_shot_goes_from_the_characters_side_to_the_point_under_the_crosshair(double yaw, double pitch)
    {
        const double Distance = 5000;
        WeaponAim aim = WeaponAim.Of(s_feet, s_barrel, s_camera, yaw, pitch, Distance);

        // The camera looks along the control rotation, over the character's right shoulder.
        (double sin, double cos) = Math.SinCos(yaw);
        Vector3D camera = new(s_feet.X + (s_camera.X * cos) - (s_camera.Y * sin), s_feet.Y + (s_camera.X * sin) + (s_camera.Y * cos), s_feet.Z + s_camera.Z);
        Vector3D target = new(camera.X + (Math.Cos(pitch) * cos * Distance), camera.Y + (Math.Cos(pitch) * sin * Distance), camera.Z + (Math.Sin(pitch) * Distance));
        AssertNear(target, aim.Target, 1e-6);

        double along = Distance3(aim.From, aim.Target);
        AssertNear(aim.Target, new Vector3D(aim.From.X + (aim.Direction.X * along), aim.From.Y + (aim.Direction.Y * along), aim.From.Z + (aim.Direction.Z * along)), 1e-6);
        Assert.InRange(Math.Sqrt(Math.Pow(aim.From.X - s_feet.X, 2) + Math.Pow(aim.From.Y - s_feet.Y, 2)), 0, 30);
    }

    [Fact]
    public void A_target_behind_the_barrel_leaves_the_shot_along_the_control_rotation()
    {
        WeaponAim aim = WeaponAim.Of(s_feet, s_barrel, s_camera, 0, 0, distance: 50);

        Assert.Equal(aim.From, aim.Target);
        AssertNear(new Vector3D(1, 0, 0), aim.Direction, 1e-9);
    }

    [Fact]
    public void The_sway_turns_the_shot_but_not_the_target()
    {
        WeaponAim still = WeaponAim.Of(s_feet, s_barrel, s_camera, 0, 0, 5000);
        WeaponAim swaying = WeaponAim.Of(s_feet, s_barrel, s_camera, 0, 0, 5000, (0.01, -0.01));

        Assert.Equal(still.Target, swaying.Target);
        Assert.Equal(0.01, Math.Atan2(swaying.Direction.Y, swaying.Direction.X) - Math.Atan2(still.Direction.Y, still.Direction.X), 1e-9);
        Assert.Equal(-0.01, Math.Asin(swaying.Direction.Z) - Math.Asin(still.Direction.Z), 1e-9);
    }

    [Fact]
    public void A_camera_far_from_the_character_counts_from_its_edge()
    {
        WeaponAim aim = WeaponAim.Of(s_feet, s_barrel, new Vector3D(-300, 0, 350), 0, 0, 1000);

        AssertNear(new Vector3D(s_feet.X - 150 + 1000, s_feet.Y, s_feet.Z + 300), aim.Target, 1e-6);
    }

    private static double Distance3(Vector3D a, Vector3D b) => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2) + Math.Pow(a.Z - b.Z, 2));

    private static void AssertNear(Vector3D expected, Vector3D actual, double tolerance) =>
        Assert.True(Distance3(expected, actual) <= tolerance, $"{expected} against {actual}");
}
