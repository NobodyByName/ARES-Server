using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.Tests.World;

/// <summary>Following a way of corners.</summary>
public sealed class ArcWayTests
{
    [Fact]
    public void The_place_to_walk_toward_goes_around_corners()
    {
        ArcWay way = Way(new Vector3D(1000, 0, 0), new Vector3D(1000, 1000, 0));

        (Double3 place, double left, double off) = way.Follow(new Double3(900, 20, 0), 400);

        Assert.Equal(new Double3(1000, 300, 0), place);
        Assert.Equal(1100, left, 6);
        Assert.Equal(20, off, 6);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    [InlineData(-100)]
    public void Where_the_way_doubles_back_it_is_walked_to_the_corner_and_back(double aside)
    {
        ArcWay way = Way(new Vector3D(1000, 0, 0), new Vector3D(-1000, 50, 0));
        Double3 at = new(700, aside, 0);
        double farthest = 0;
        for (int step = 0; step < 1000 && way.Follow(at, 0).Left > 10; step++)
        {
            Double3 toward = way.Follow(at, 300).Place - at;
            at += toward * Math.Min(1, 10 / Math.Max(toward.Length(), 1e-6));
            farthest = Math.Max(farthest, at.X);
        }

        Assert.InRange(farthest, 980, 1010);
        Assert.InRange(at.X, -1001, -980);
    }

    private static ArcWay Way(params Vector3D[] corners)
    {
        ArcWay way = new();
        way.Begin(new Double3(0, 0, 0), corners);
        return way;
    }
}
