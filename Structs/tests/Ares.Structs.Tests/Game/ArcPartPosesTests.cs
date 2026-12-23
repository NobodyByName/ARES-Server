using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Tests.Game;

public sealed class ArcPartPosesTests
{
    // Half a step of a 24-bit location, in centimetres.
    private const double LocationTolerance = 0.05;
    private const double AngleTolerance = 0.002;

    [Fact]
    public void A_pose_reads_back_as_it_was_written()
    {
        PendulumCodec codec = PendulumCodec.Default;
        ArcPartPose thigh = new(23, PendulumRotations.FromRotation(-0.96, 0.87, 0.3, ArcPartPoses.RotationField), new Vector3D(492681.2, 556372.3, -44376.6));
        ArcPartPose shin = new(20, PendulumRotations.FromRotation(2.2, -0.4, -0.1, ArcPartPoses.RotationField), new Vector3D(-12.5, 0, 799000), 0);

        byte[] value = codec.Value(ArcPartPoses.DescriptorId, new ArcPartPoses([thigh, shin]).Values());
        ArcPartPoses read = ArcPartPoses.FromValue(value);

        Assert.Equal([23, 20], read.Parts.Select(part => part.PartId));
        Assert.Equal([ArcPartPose.OnBody, (byte)0], read.Parts.Select(part => part.State));
        Assert.All(read.Parts.Zip([thigh, shin]), pair =>
        {
            Assert.Equal(pair.Second.Rotation, pair.First.Rotation);
            Assert.Equal(pair.Second.Location.X, pair.First.Location.X, LocationTolerance);
            Assert.Equal(pair.Second.Location.Y, pair.First.Location.Y, LocationTolerance);
            Assert.Equal(pair.Second.Location.Z, pair.First.Location.Z, LocationTolerance);
        });
        Assert.Equal(-0.96, PendulumRotations.Yaw(read.Parts[0].Rotation, ArcPartPoses.RotationField), AngleTolerance);
        Assert.Equal(value, codec.Value(ArcPartPoses.DescriptorId, read.Values()));
    }

    [Fact]
    public void No_parts_are_the_variables_default()
    {
        Assert.Empty(new ArcPartPoses([]).Values());
        Assert.Empty(ArcPartPoses.FromValue(PendulumCodec.Default.DefaultValue(ArcPartPoses.DescriptorId)).Parts);
    }

    [Fact]
    public void What_does_not_fit_is_refused()
    {
        ArcPartPose part = new(1, ArcPartPoses.RotationField.Default, default);

        Assert.Throws<ArgumentException>(() => new ArcPartPoses([.. Enumerable.Repeat(part, ArcPartPoses.Capacity + 1)]).Values());
        Assert.Throws<ArgumentException>(() => new ArcPartPoses([part with { PartId = -1 }]).Values());
        Assert.Throws<ArgumentException>(() => new ArcPartPoses([part with { State = ArcPartPose.MaxState + 1 }]).Values());
    }
}
