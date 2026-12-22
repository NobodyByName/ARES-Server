using System.Numerics;
using Ares.Common.Maps;
using Ares.GameDataExtract.Items;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Loot;

namespace Ares.GameDataExtract.Tests;

public sealed class PickupBodyReaderTests
{
    [Fact]
    public void A_box_gives_its_corners_and_middle_at_the_pickups_scale()
    {
        CollisionBody box = Body([new CollisionBox(new Vector3(0, 0, 10), System.Numerics.Quaternion.Identity, new Vector3(30, 4, 10))], []);

        PickupBody body = PickupBodyReader.Of("item", box, new Vector3D(2, 1, 1))!;

        Assert.Equal(("item", new Vector3D(0, 0, 10)), (body.Item, body.CenterOfMass));
        Assert.Equal(8, body.Points.Length);
        Assert.All(body.Points, point => Assert.Equal((60.0, 4.0, 10.0), (Math.Abs(point.X), Math.Abs(point.Y), Math.Abs(point.Z - 10))));
        Assert.Equal(Math.Sqrt((60 * 60) + (4 * 4) + (10 * 10)), body.BoundsRadius, 2);
    }

    [Fact]
    public void The_centre_of_mass_lies_nearer_the_larger_shape()
    {
        CollisionBody uneven = Body(
            [new CollisionBox(new Vector3(-10, 0, 0), System.Numerics.Quaternion.Identity, new Vector3(10, 5, 5))],
            [new CollisionSphere(new Vector3(20, 0, 0), 2)]);

        PickupBody body = PickupBodyReader.Of("item", uneven, Vector3D.One)!;

        Assert.InRange(body.CenterOfMass.X, -10, -9);
        Assert.Equal(22, body.Points.Max(point => point.X));
        Assert.Equal(-20, body.Points.Min(point => point.X));
    }

    [Fact]
    public void Collision_without_a_shape_gives_no_body() => Assert.Null(PickupBodyReader.Of("item", Body([], []), Vector3D.One));

    private static CollisionBody Body(CollisionBox[] boxes, CollisionSphere[] spheres) => new("mesh", [.. boxes], [.. spheres], [], [], []);
}
