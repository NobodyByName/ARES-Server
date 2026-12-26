using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Quaternion = Ares.Structs.Core.Geometry.Quaternion;

namespace Ares.Raid.Tests.World;

/// <summary>How the body of a Skulker tilts with the ground and with the thrusters it lost.</summary>
public sealed class ArcHoverTiltTests
{
    private const double Step = 1.0 / 30;
    private const double Height = 20;
    private const double Slope = 20;

    // Read by each test, not once for the class: without game data that would fail them all instead of skipping them.
    private static ArcCrawlingProfile Skulker => (ArcCrawlingProfile)TestGameData.Raid.ArcBuilds[Arcs.Skulker].Profile.Movement!;

    [Theory]
    [InlineData(0)]
    [InlineData(37)]
    [InlineData(90)]
    [InlineData(200)]
    public void On_a_slope_it_stands_square_to_the_ground_facing_where_it_did(double yaw)
    {
        Quaternion turn = SyntheticMaps.Rotation(Slope, 0, 1, 0);
        ArcCrawlerBody body = Placed(Ground((new Vector3(2000, 2000, 10), default, turn)), yaw);

        Double3 normal = ArcHoverMath.Rotate(turn, ArcHoverMath.Up);
        Assert.InRange(ArcHoverMath.Angle(body.Up, normal), 0, 0.1);
        Assert.Equal(Height + 10, Double3.Dot(body.At, normal), 1);
        Assert.Equal(yaw, (Heading(body) + 360) % 360, 3);
        Assert.Equal(0, Double3.Dot(body.Up, body.Ahead), 6);
        Assert.Equal(ArcLegAngles.AtRest, body.Tilt!.Legs);
    }

    [Fact]
    public void Onto_a_slope_it_tilts_as_it_goes()
    {
        // The slope goes up from where the floor is at 500.
        Quaternion turn = SyntheticMaps.Rotation(-Slope, 0, 1, 0);
        Double3 along = ArcHoverMath.Rotate(turn, new Double3(1, 0, 0));
        Double3 normal = ArcHoverMath.Rotate(turn, ArcHoverMath.Up);
        Double3 middle = new Double3(500, 0, 0) + (along * 1000) - (normal * 10);
        ArcCrawlerBody body = Placed(Ground((new Vector3(2000, 2000, 10), new Vector3D(0, 0, -10), Quaternion.Identity), (new Vector3(1000, 500, 10), middle.ToVector3D(), turn)), 0);
        Assert.Equal(ArcHoverMath.Up, body.Up);

        double farthest = 0;
        double before = 0;
        for (int step = 0; step < 3 / Step; step++)
        {
            Walk(body, new Double3(2000, 0, 0));
            double pitch = ArcHoverMath.ToRotator(body.Turn).Pitch;
            Assert.InRange(pitch, before - 1e-6, Slope + 0.1);
            farthest = Math.Max(farthest, pitch - before);
            before = pitch;
        }

        Assert.InRange(ArcHoverMath.Angle(body.Up, normal), 0, 0.1);
        Assert.InRange(farthest, 1, 12.1);
        Assert.Equal(0, Heading(body), 1);
    }

    [Theory]
    [InlineData(1.8, 1, -1, 0)]
    [InlineData(20, 0, -1, 0, 1)]
    [InlineData(20, 0, 1, 2, 3)]
    [InlineData(20, 1, 0, 0, 2)]
    [InlineData(20, -1, 0, 1, 3)]
    [InlineData(0, 0, 0, 0, 3)]
    [InlineData(20, 1, -1, 0, 1, 2)]
    public void It_leans_to_the_side_that_lost_its_thrusters(double lean, int ahead, int right, params int[] lost)
    {
        ArcCrawlerBody body = Placed(Ground((new Vector3(2000, 2000, 10), new Vector3D(0, 0, -10), Quaternion.Identity)), 0);
        body.Tilt!.Keep(Working(lost));
        Run(body, 0.2);
        Assert.InRange(ArcHoverMath.Angle(body.Up, ArcHoverMath.Up), 0, Math.Min(lean, 6.9) + 0.01);

        Run(body, 2);
        Assert.Equal(lean, ArcHoverMath.Angle(body.Up, ArcHoverMath.Up), 2);
        Assert.Equal((ahead, right), (Side(body.Up.X), Side(body.Up.Y)));
        Assert.Equal(0, Heading(body), 6);
        Assert.InRange(body.At.Z, 0, Height + 0.01);
        Assert.Equal(lean > 2, body.At.Z < Height - 10);
        return;

        // Which way it leans, but for the bit it leans aside because its thrusters are not quite evenly placed.
        static int Side(double up) => Math.Abs(up) < 0.02 ? 0 : Math.Sign(up);
    }

    [Fact]
    public void Without_thrusters_it_lies_flat_on_the_ground()
    {
        ArcCrawlerBody body = Placed(Ground((new Vector3(2000, 2000, 10), new Vector3D(0, 0, -10), Quaternion.Identity)), 0);
        body.Tilt!.Keep(Working([0, 1]));
        Run(body, 2);
        body.Tilt!.Keep(Working([0, 1, 2, 3]));
        Run(body, 2);
        Assert.Equal((ArcHoverMath.Up, -3.0), (body.Up, body.At.Z));
    }

    [Fact]
    public void Its_legs_turn_to_uneven_ground_each_on_its_own()
    {
        // A slab under the front of its left leg only.
        ArcCrawlerBody body = Placed(Ground((new Vector3(2000, 2000, 10), new Vector3D(0, 0, -10), Quaternion.Identity), (new Vector3(30, 30, 6), new Vector3D(43, -47, 6), Quaternion.Identity)), 0);
        Run(body, 0.5);
        Assert.InRange(ArcHoverMath.ToRotator(body.Turn).Pitch, 3, 5);
        Assert.InRange(body.Tilt!.Legs.LeftPitch, 3, 5);
        Assert.InRange(body.Tilt!.Legs.RightPitch, -5, -3);

        // A leg that lost both of its thrusters goes back to its rest.
        body.Tilt!.Keep(Working([0, 1]));
        Run(body, 1);
        Assert.Equal(0, body.Tilt!.Legs.LeftPitch);
    }

    [Fact]
    public void Off_the_edge_of_a_floor_it_does_not_tip_over()
    {
        ArcCrawlerBody body = Placed(Ground((new Vector3(20, 2000, 10), new Vector3D(0, 0, -10), Quaternion.Identity), (new Vector3(2000, 2000, 10), new Vector3D(0, 0, -200), Quaternion.Identity)), 0);
        Run(body, 1);
        Assert.Equal(ArcHoverMath.Up, body.Up);
    }

    [Fact]
    public void On_the_steep_side_of_a_stone_it_stays_level_with_the_ground_around()
    {
        // A ridge of a block turned on its edge, narrower than the body, whose side is under its middle.
        Quaternion turn = SyntheticMaps.Rotation(40, 0, 1, 0);
        ArcCrawlerBody body = Placed(Ground((new Vector3(2000, 2000, 10), new Vector3D(0, 0, -10), Quaternion.Identity), (new Vector3(10, 10, 10), new Vector3D(-3, 0, -3), turn)), 0);
        Run(body, 1);
        Assert.InRange(body.Foot.Z, 3, 15);
        Assert.InRange(ArcHoverMath.Angle(body.Up, ArcHoverMath.Up), 0, 0.1);
    }

    [Theory]
    [InlineData]
    [InlineData(0, 1)]
    [InlineData(0, 2)]
    [InlineData(0, 1, 2)]
    public void Leaning_or_not_it_goes_over_a_ledge_down_to_the_floor(params int[] lost)
    {
        ArcCrawlerBody body = Placed(Ground((new Vector3(200, 2000, 10), new Vector3D(0, 0, -10), Quaternion.Identity), (new Vector3(4000, 4000, 10), new Vector3D(0, 0, -210), Quaternion.Identity)), 0);
        body.Tilt!.Keep(Working(lost));
        body.Drive = lost.Length == 0 ? ArcCrawlingMultipliers.Unbroken : Skulker.BrokenThrusterMultipliers[lost.Length - 1];
        Run(body, 1);
        for (int step = 0; step < 12 / Step; step++)
        {
            if (body.Stance == ArcCrawlerStance.Walking)
            {
                Walk(body, new Double3(1500, 0, 0));
            }
            else
            {
                body.Step(Step);
            }
        }

        Assert.Equal(-200, body.Foot.Z, 1);
        Assert.InRange(body.Foot.X, 400, 1510);
    }

    [Fact]
    public void Its_file_places_as_many_thrusters_as_it_has() =>
        Assert.Equal(Arcs.Skulker.Blackboard.Thrusters, Skulker.Tilt!.Thrusters.Count);

    private static bool[] Working(int[] lost) => [.. Enumerable.Range(0, 4).Select(thruster => !lost.Contains(thruster))];

    private static double Heading(ArcCrawlerBody body) => Math.Atan2(body.Ahead.Y, body.Ahead.X) * 180 / Math.PI;

    private static void Run(ArcCrawlerBody body, double seconds)
    {
        for (int step = 0; step < seconds / Step; step++)
        {
            body.Walk(Step, null, 0, 0);
        }
    }

    private static void Walk(ArcCrawlerBody body, Double3 goal) => body.Walk(Step, goal, Skulker.AlertSpeed, 10000);

    private static ArcCrawlerBody Placed(CollisionWorld ground, double yaw)
    {
        ArcCrawlerBody body = new(Skulker, ground);
        body.Place(new Double3(0, 0, 100), yaw * Math.PI / 180);
        return body;
    }

    // Boxes to stand on, each with its half extents, its middle and how it is turned.
    private static CollisionWorld Ground(params (Vector3 Half, Vector3D At, Quaternion Turn)[] boxes)
    {
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        for (int box = 0; box < boxes.Length; box++)
        {
            int body = builder.AddBody(SyntheticMaps.Body($"/Game/Test/SM_Box{box}.SM_Box{box}", boxes: [SyntheticMaps.Box(boxes[box].Half)]));
            builder.AddPlacement(body, cell, SyntheticMaps.At(boxes[box].At.X, boxes[box].At.Y, boxes[box].At.Z, boxes[box].Turn),
                CollisionChannelMask.Of(GameCollisionChannels.Minion));
        }

        return new CollisionWorld(builder.Build());
    }
}
