using Ares.Common.GameData;
using Ares.Structs.Game.Physics;

namespace Ares.Common.Tests;

public sealed class BlastPushTests
{
    [Theory]
    [InlineData(0, ForceMagnitude.VeryHeavy)]
    [InlineData(249, ForceMagnitude.VeryHeavy)]
    [InlineData(251, ForceMagnitude.Heavy)]
    [InlineData(749, ForceMagnitude.Medium)]
    [InlineData(1000, ForceMagnitude.Small)]
    [InlineData(1001, ForceMagnitude.None)]
    public void An_even_push_weakens_class_by_class_over_equal_shares_of_its_radius(double distance, ForceMagnitude strength) =>
        Assert.Equal(strength, BlastPush.Even(1000, ForceMagnitude.VeryHeavy, ForceMagnitude.Small).At(distance));

    [Fact]
    public void A_push_of_one_class_holds_up_to_its_edge()
    {
        BlastPush push = BlastPush.Even(100, ForceMagnitude.Medium, ForceMagnitude.Medium);
        Assert.Equal((ForceMagnitude.Medium, ForceMagnitude.None), (push.At(100), push.At(101)));
    }

    [Fact]
    public void A_push_without_steps_pushes_no_one() => Assert.Equal(ForceMagnitude.None, new BlastPush(100, []).At(0));
}
