using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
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

    [Fact]
    public void It_slows_down_before_a_corner_as_much_as_it_is_sharp()
    {
        double sharp = PaceAt(980, new Vector3D(1000, 0, 0), new Vector3D(1000, 1000, 0));
        double slight = PaceAt(980, new Vector3D(1000, 0, 0), new Vector3D(2000, 300, 0));
        double back = PaceAt(980, new Vector3D(1000, 0, 0), new Vector3D(0, 100, 0));

        Assert.InRange(sharp, 200, 450);
        Assert.Equal(800, slight, 6);
        Assert.InRange(back, 100, 200);

        // Several small corners in a row are one large one, and far from it, it goes at full speed.
        Assert.InRange(PaceAt(980, new Vector3D(1000, 0, 0), new Vector3D(1080, 40, 0), new Vector3D(1120, 120, 0), new Vector3D(1120, 1000, 0)), 200, 500);
        Assert.Equal(800, PaceAt(0, new Vector3D(3000, 0, 0), new Vector3D(3000, 1000, 0)), 6);
    }

    // How fast a runner on its way along the first piece may go that turns 70 degrees and slows by 300 cm/s in a second.
    private static double PaceAt(double along, params Vector3D[] corners)
    {
        ArcWay way = Way(corners);
        Double3 at = new(along, 0, 0);
        way.Follow(at, 0);
        return way.Pace(at, 70, 300, 800);
    }

    private static ArcWay Way(params Vector3D[] corners)
    {
        ArcWay way = new();
        way.Begin(new Double3(0, 0, 0), corners);
        return way;
    }
}
