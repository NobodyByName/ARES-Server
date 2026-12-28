using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Tests.Game;

public sealed class ArcHeadTransformTests
{
    [Fact]
    public void A_transform_reads_back_as_it_was_written()
    {
        ArcHeadTransform written = new(PendulumRotations.FromYaw(0.5, ArcHeadTransform.RotationField), new Vector3D(300, 0, 0), new Vector3D(0, 2, 0),
            new Vector3D(1000, -2000, 300), new Rotator(-30, 200, 180), 7);
        ArcHeadTransform read = ArcHeadTransform.Read(Bytes(written));

        Assert.Equal(written.Rotation, read.Rotation);
        Assert.Equal(7, read.SurfaceTrackMoverId);
        Assert.InRange(read.Location.Y, -2000.1, -1999.9);
        Assert.InRange(read.Head.Yaw, -160.8, -159.2);
        Assert.InRange(read.Head.Pitch, -30.8, -29.2);
        Assert.Equal(0, read.Head.Roll);
    }

    [Fact]
    public void An_arc_at_rest_that_looks_ahead_sends_nothing()
    {
        ArcHeadTransform rest = new(ArcHeadTransform.RotationField.Default, default, default, default, default, 0);

        Assert.Empty(rest.Values());
        Assert.Equal(0, ArcHeadTransform.Read(PendulumCodec.Default.DefaultValue(ArcHeadTransform.DescriptorId)).SurfaceTrackMoverId);
    }

    [Fact]
    public void A_mover_id_outside_its_field_is_refused()
    {
        ArcHeadTransform transform = new(ArcHeadTransform.RotationField.Default, default, default, default, default, ArcGroundTransform.MaxSurfaceTrackMoverId);
        Assert.Throws<ArgumentException>(transform.Values);
        Assert.Throws<ArgumentException>(() => (transform with { SurfaceTrackMoverId = -1 }).Values());
    }

    private static byte[] Bytes(ArcHeadTransform transform) => PendulumCodec.Default.Value(ArcHeadTransform.DescriptorId, transform.Values());
}
