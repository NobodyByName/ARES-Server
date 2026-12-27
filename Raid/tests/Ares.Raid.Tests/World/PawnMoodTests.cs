using Ares.Raid.World.Movement;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World;

public sealed class PawnMoodTests
{
    [Fact]
    public void CooldownValue_returns_zero_for_nan_and_degenerate_ranges()
    {
        PawnMood nan = new(float.NaN, false, false, false, false);
        Assert.Equal(0UL, nan.CooldownValue(256));

        PawnMood active = new((float)MoodStateParameters.CooldownRangeSeconds, true, false, false, false);
        Assert.Equal(0UL, active.CooldownValue(0));
        Assert.Equal(0UL, active.CooldownValue(1));
    }

    [Fact]
    public void CooldownValue_clamps_infinities_and_scales_full_range()
    {
        PawnMood positive = new(float.PositiveInfinity, true, false, false, false);
        PawnMood negative = new(float.NegativeInfinity, false, false, false, false);
        PawnMood full = new((float)MoodStateParameters.CooldownRangeSeconds, true, false, false, false);

        Assert.Equal(255UL, positive.CooldownValue(256));
        Assert.Equal(0UL, negative.CooldownValue(256));
        Assert.Equal(255UL, full.CooldownValue(256));
    }
}
