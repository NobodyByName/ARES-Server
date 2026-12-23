using Ares.Structs.Game.Enemies;

namespace Ares.Structs.Tests.Game;

public sealed class SpotterArcTests
{
    [Fact]
    public void It_shows_its_state_like_the_snitch()
    {
        (ArcBlackboard spotter, ArcBlackboard snitch) = (SpotterArc.Class.Blackboard, SnitchArc.Class.Blackboard);
        Assert.Equal(snitch.InitialState.Select(variable => (variable.Slot, variable.Position, variable.Size, variable.DescriptorId)),
            spotter.InitialState.Select(variable => (variable.Slot, variable.Position, variable.Size, variable.DescriptorId)));
        Assert.Equal(8, spotter.Thrusters);
    }

    [Fact]
    public void It_alerts_others_but_calls_none()
    {
        ArcSignals signals = SpotterArc.Class.Signals!;
        Assert.Null(signals.Call);
        Assert.NotNull(SnitchArc.Class.Signals!.Call);
        Assert.Equal((SpotterArc.HeadPartId, SpotterArc.AlertCapabilityId), (signals.Alert.PartId, signals.Alert.CapabilityId));
        Assert.Equal(7, new[] { signals.Alert.WindUp, signals.Alert.Idle }.Concat(signals.Alert.AfterWindUp).Distinct().Count());
    }

    [Fact]
    public void Every_arc_has_a_threat_level() => Assert.All(Arcs.All, arc => Assert.True(ArcThreat.Of(arc) > 0, arc.Name));
}
