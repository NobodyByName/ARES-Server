using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Tests.Game;

public sealed class ArcGroundTransformTests
{
    private const double BallRadius = 28.5;

    // One step of a velocity (cm/s), of an angular velocity (degrees per second) and of a location (cm).
    private const double VelocityStep = 4000.0 / 511;
    private const double LocationStep = 1600000.0 / 16777215;

    [Fact]
    public void A_resting_transform_holds_the_bytes_official_sends()
    {
        byte[] official = Convert.FromHexString("180000002b01000067000000000000000e0002010300000000010000ff00000000010000000100000001000000010000deddca0041ded400c57979002d000000");

        ArcGroundTransform read = ArcGroundTransform.Read(official);

        Assert.Equal(45, read.SurfaceTrackMoverId);
        Assert.InRange(read.Location.X, 467916.6, 467916.8);
        Assert.InRange(read.Location.Y, 530426.1, 530426.3);
        Assert.InRange(read.Location.Z, -40777.2, -40777.0);
        Assert.Equal((0.0, -VelocityStep, 0.0), (read.Velocity.X, read.Velocity.Y, read.Velocity.Z));
        Assert.Equal(default, read.AngularVelocity);
        Assert.Equal(official, Bytes(read));
    }

    [Fact]
    public void A_fast_roll_holds_each_axis_to_its_field()
    {
        byte[] official = Convert.FromHexString("d40000001f00000042000000b80000000e0103000200000082010000dd000000ff00000046010000ff010000fe00000025e4c700bc15d900c6c3790024000000");
        ArcGroundTransform read = ArcGroundTransform.Read(official);
        Vector3D velocity = new(130 * VelocityStep, -35 * VelocityStep, -VelocityStep);

        // A ball that rolls without slipping: 2046 degrees per second about Y, more than the field says.
        Vector3D rolling = new(-velocity.Y / BallRadius, velocity.X / BallRadius, -2 * VelocityStep * Math.PI / 180);
        Assert.True(rolling.Y * 180 / Math.PI > ArcTransform.AngularVelocityRangeDegrees);

        Assert.Equal(official, Bytes(new ArcGroundTransform(read.Rotation, velocity, rolling, read.Location, 36)));
        Assert.Equal(255 * VelocityStep * Math.PI / 180, read.AngularVelocity.Y, 9);
        Assert.Equal(70 * VelocityStep * Math.PI / 180, read.AngularVelocity.X, 9);
    }

    [Fact]
    public void Default_bytes_read_as_an_arc_at_rest()
    {
        ArcGroundTransform read = ArcGroundTransform.Read(PendulumCodec.Default.DefaultValue(ArcGroundTransform.DescriptorId));

        Assert.Equal(ArcGroundTransform.RotationField.Default, read.Rotation);
        Assert.Equal((default, default, 0), (read.Velocity, read.AngularVelocity, read.SurfaceTrackMoverId));
        Assert.InRange(Math.Abs(read.Location.X), 0, LocationStep);
        Assert.Empty(new ArcGroundTransform(read.Rotation, default, default, default, 0).Values());
    }

    [Fact]
    public void Its_fields_are_the_flying_transforms_but_the_last()
    {
        IReadOnlyList<PendulumField> ground = PendulumRegistry.Descriptors[ArcGroundTransform.DescriptorId].Fields;
        IReadOnlyList<PendulumField> flying = PendulumRegistry.Descriptors[ArcTransform.DescriptorId].Fields;

        Assert.Equal(ArcGroundTransform.SurfaceTrackMoverIdField + 1, ground.Count);
        for (int field = ArcTransform.VelocityXField; field < ArcGroundTransform.SurfaceTrackMoverIdField; field++)
        {
            Assert.Equal(((PendulumScalarField)flying[field]).Maximum, ((PendulumScalarField)ground[field]).Maximum);
            Assert.Equal(((PendulumScalarField)flying[field]).Default, ((PendulumScalarField)ground[field]).Default);
        }

        Assert.Equal((uint)ArcGroundTransform.MaxSurfaceTrackMoverId, ((PendulumScalarField)ground[ArcGroundTransform.SurfaceTrackMoverIdField]).Maximum);
        Assert.Equal(ArcGroundTransform.LocationRange.Highest + 1, ((PendulumScalarField)ground[ArcTransform.PositionXField]).Maximum);
    }

    [Fact]
    public void Values_outside_their_fields_are_refused()
    {
        ArcGroundTransform transform = new(ArcGroundTransform.RotationField.Default, default, default, default, ArcGroundTransform.MaxSurfaceTrackMoverId);
        Assert.Throws<ArgumentException>(transform.Values);
        Assert.Throws<ArgumentException>(() => (transform with { SurfaceTrackMoverId = -1 }).Values());
        Assert.Throws<ArgumentException>(() => (transform with { SurfaceTrackMoverId = 0, Velocity = new Vector3D(double.NaN, 0, 0) }).Values());
    }

    private static byte[] Bytes(ArcGroundTransform transform) => PendulumCodec.Default.Value(ArcGroundTransform.DescriptorId, transform.Values());
}
