using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class HarvesterCoreTests
{
    [Fact]
    public void Verified_venting_and_opening_defaults_match_extracted_core_parameters()
    {
        HarvesterVenting venting = HarvesterCoreClasses.DefaultVenting;

        Assert.Equal("IdleVentingCycle", HarvesterCoreClasses.IdleVentingCycle);
        Assert.Equal("VentingPrepCycle", HarvesterCoreClasses.VentingPrepCycle);
        Assert.Equal("VentingDuration", HarvesterCoreClasses.VentingDuration);
        Assert.Equal("OpeningDuration", HarvesterCoreClasses.OpeningDuration);
        Assert.Equal("VentingHeatAmount", HarvesterCoreClasses.VentingHeatAmount);
        Assert.Equal("VentingHeatIncreasePerStep", HarvesterCoreClasses.VentingHeatIncreasePerStep);
        Assert.Equal("MaxVentingHeatAmount", HarvesterCoreClasses.MaxVentingHeatAmount);
        Assert.Equal("HeatBaseline", HarvesterCoreClasses.HeatBaseline);
        Assert.Equal("HeatBaselineIncreasePerStep", HarvesterCoreClasses.HeatBaselineIncreasePerStep);
        Assert.Equal("MaxHeatBaseline", HarvesterCoreClasses.MaxHeatBaseline);

        Assert.Equal(3, HarvesterCoreClasses.DefaultOpeningDuration);
        Assert.Equal(new HarvesterVenting(
            IdleSeconds: 45,
            WarningSeconds: 5,
            Seconds: 7,
            Heat: 0.5,
            HeatStep: 0.025,
            MaxHeat: 0.7,
            Baseline: 0,
            BaselineStep: 0.025,
            MaxBaseline: 0.4), venting);
    }

    [Theory]
    [InlineData(0, 0.5)]
    [InlineData(1, 0.525)]
    [InlineData(4, 0.6)]
    [InlineData(8, 0.7)]
    [InlineData(20, 0.7)]
    public void Venting_heat_steps_up_and_clamps_at_max(int ventingsBefore, double expected)
    {
        Assert.Equal(expected, HarvesterCoreClasses.DefaultVenting.HeatOf(ventingsBefore), precision: 6);
    }

    [Theory]
    [InlineData(0, 0.0)]
    [InlineData(1, 0.025)]
    [InlineData(8, 0.2)]
    [InlineData(16, 0.4)]
    [InlineData(30, 0.4)]
    public void Heat_baseline_steps_up_and_clamps_at_max(int ventingsBefore, double expected)
    {
        Assert.Equal(expected, HarvesterCoreClasses.DefaultVenting.BaselineOf(ventingsBefore), precision: 6);
    }
}
