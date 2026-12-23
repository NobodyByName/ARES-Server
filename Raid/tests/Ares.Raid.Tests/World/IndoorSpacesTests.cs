using Ares.Raid.World.Actors;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

public sealed class IndoorSpacesTests
{
    [Fact]
    public void A_point_in_a_box_is_indoors_whatever_way_the_box_is_turned()
    {
        // 10 m long and 2 m wide, turned by 90 degrees: its length runs along Y.
        IndoorSpaces spaces = new([Box(IndoorVolumeKind.Indoor, new Vector3D(5000, 5000, 0), new Vector3D(500, 100, 150), new Rotator(0, 90, 0))], []);

        Assert.True(spaces.IsIndoors(new Vector3D(5000, 5450, 100)));
        Assert.True(spaces.IsIndoors(new Vector3D(5090, 4550, -100)));
        Assert.False(spaces.IsIndoors(new Vector3D(5450, 5000, 100)));
        Assert.False(spaces.IsIndoors(new Vector3D(5000, 5000, 200)));
        Assert.False(spaces.IsIndoors(new Vector3D(-50000, 5000, 0)));
    }

    [Fact]
    public void A_box_larger_than_a_grid_square_holds_every_point_in_it()
    {
        IndoorSpaces spaces = new([Box(IndoorVolumeKind.Indoor, default, new Vector3D(9000, 7000, 300), new Rotator(0, 30, 0))], []);

        foreach ((double x, double y) in (ReadOnlySpan<(double, double)>)[(0, 0), (8900, 0), (-8900, 6900), (8900, -6900), (0, 6900)])
        {
            Assert.True(spaces.IsIndoors(new Rotator(0, 30, 0).Rotate(new Vector3D(x, y, 0))));
            Assert.False(spaces.IsIndoors(new Rotator(0, 30, 0).Rotate(new Vector3D(x + (x < 0 ? -9200 : 9200), y, 0))));
        }
    }

    [Fact]
    public void An_override_box_decides_over_the_indoor_boxes_it_overlaps()
    {
        IndoorSpaces spaces = new(
        [
            Box(IndoorVolumeKind.Indoor, default, new Vector3D(500, 500, 500), default),
            Box(IndoorVolumeKind.ColdOverride, new Vector3D(400, 0, 0), new Vector3D(100, 100, 100), default),
            Box(IndoorVolumeKind.WarmOverride, new Vector3D(2000, 0, 0), new Vector3D(100, 100, 100), default),
        ], []);

        Assert.True(spaces.IsIndoors(default));
        Assert.False(spaces.IsIndoors(new Vector3D(400, 0, 0)));
        Assert.True(spaces.IsIndoors(new Vector3D(2000, 0, 0)));
    }

    [Fact]
    public void A_box_of_an_inactive_data_layer_is_not_there()
    {
        IndoorVolumePlacement box = Box(IndoorVolumeKind.Indoor, default, new Vector3D(100, 100, 100), default) with { DataLayer = "Snow" };

        Assert.False(new IndoorSpaces([box], ["Rain"]).IsIndoors(default));
        Assert.True(new IndoorSpaces([box], ["Rain", "Snow"]).IsIndoors(default));
    }

    private static IndoorVolumePlacement Box(IndoorVolumeKind kind, Vector3D center, Vector3D halfExtent, Rotator rotation) =>
        new("/Game/Map", "Box", kind, center, rotation, halfExtent);
}
