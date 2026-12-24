using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Tests.Game;

public sealed class ArcFeetTests
{
    // Half a step of a 21-bit point and of a cycle's two numbers.
    private const double PointTolerance = 0.4;
    private const double PhaseTolerance = 0.0002;
    private const double SecondsTolerance = 0.004;

    private static readonly ArcFoot s_standing = new(PendulumRotations.FromYaw(1.2, ArcFeet.RotationField), new Vector3D(-12000.5, 34000.25, 1120),
        new Vector3D(1455, 1156, 674), new Vector3D(-12000.5, 34000.25, 1000), true, PhysicalSurfaceType.SaltFlat);

    private static readonly ArcFoot s_stepping = new(PendulumRotations.FromYaw(-2.9, ArcFeet.RotationField), new Vector3D(799000, -799000, 1400),
        new Vector3D(-30, -1870, 660), new Vector3D(798000, -798500, 900), false)
    {
        ForcedStart = 162.5,
        ForcedLength = 19,
    };

    [Fact]
    public void Feet_read_back_as_they_were_written()
    {
        byte[] value = PendulumCodec.Default.Value(ArcFeet.DescriptorId, new ArcFeet([s_standing, s_stepping, s_stepping with { Destroyed = true }]).Values());
        ArcFeet read = ArcFeet.FromValue(value);

        Assert.All(read.Feet.Zip([s_standing, s_stepping, s_stepping with { Destroyed = true }], (first, second) => (Read: first, Written: second)), pair =>
        {
            Assert.Equal(pair.Written.Rotation, pair.Read.Rotation);
            Near(pair.Written.Location, pair.Read.Location);
            Near(pair.Written.Bend, pair.Read.Bend);
            Near(pair.Written.Foothold, pair.Read.Foothold);
            Assert.Equal(pair.Written.Standing, pair.Read.Standing);
            Assert.Equal(pair.Written.Surface, pair.Read.Surface);
            Assert.Equal(pair.Written.Destroyed, pair.Read.Destroyed);
            Assert.Equal(pair.Written.ForcedStart, pair.Read.ForcedStart, 0.1);
            Assert.Equal(pair.Written.ForcedLength, pair.Read.ForcedLength);
        });
        Assert.Equal(3, read.Feet.Count);
        Assert.Equal(value, PendulumCodec.Default.Value(ArcFeet.DescriptorId, read.Values()));
    }

    [Fact]
    public void No_feet_are_the_variables_default()
    {
        Assert.Empty(new ArcFeet([]).Values());
        Assert.Empty(ArcFeet.FromValue(PendulumCodec.Default.DefaultValue(ArcFeet.DescriptorId)).Feet);
    }

    [Fact]
    public void Feet_that_do_not_fit_are_refused()
    {
        Assert.Throws<ArgumentException>(() => new ArcFeet([.. Enumerable.Repeat(s_standing, ArcFeet.Capacity + 1)]).Values());
        Assert.Throws<ArgumentException>(() => new ArcFeet([s_standing with { ForcedLength = -1 }]).Values());
        Assert.Throws<ArgumentException>(() => new ArcFeet([s_standing with { ForcedLength = 1024 }]).Values());
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(0.25, 4.6)]
    [InlineData(0.999, 2.3)]
    public void A_step_cycle_reads_back_as_it_was_written(double phase, double seconds)
    {
        byte[] value = PendulumCodec.Default.Value(ArcStepCycle.DescriptorId, new ArcStepCycle(phase, seconds).Values());
        ArcStepCycle read = ArcStepCycle.FromValue(value);

        Assert.Equal(phase, read.Phase, PhaseTolerance);
        Assert.Equal(seconds, read.Seconds, SecondsTolerance);
        Assert.Equal(value, PendulumCodec.Default.Value(ArcStepCycle.DescriptorId, read.Values()));
    }

    [Fact]
    public void A_cycle_of_one_second_that_just_began_is_the_variables_default() => Assert.Empty(new ArcStepCycle(0, 1).Values());

    private static void Near(Vector3D expected, Vector3D actual)
    {
        Assert.Equal(expected.X, actual.X, PointTolerance);
        Assert.Equal(expected.Y, actual.Y, PointTolerance);
        Assert.Equal(expected.Z, actual.Z, PointTolerance);
    }
}
