using Ares.Common.Game.Enemies;
using Ares.Raid.World.Enemies;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.Tests.World;

/// <summary>A Wasp alarmed by a hit on another ARC, by its group after a shot it heard itself, and by a loud thing the world does.</summary>
public sealed partial class ArcAwarenessTests
{
    [Fact]
    public void A_distress_turns_it_alert_toward_the_shooter_and_makes_the_shooter_its_target()
    {
        List<ArcAlertnessChange> changes = [];
        ArcAwareness wasp = new(Profile) { Changed = changes.Add };
        Vector3D shooter = new(3000, 0, 0);
        wasp.Distress(Player, shooter, s_wasp, 1);
        Assert.True(Assert.Single(changes) is { From: ArcAiState.Idle, To: ArcAiState.Alert, ToTarget: Player, Cause: { Sense: ArcSense.Distress, Name: "distress" } });
        Assert.Equal(new ArcPerception(ArcAiState.Alert, Player, null, false, shooter, 1, shooter, true), wasp.Perception);
        Assert.Equal((int)Profile.Distress.Awareness, wasp.Awareness);
    }

    [Fact]
    public void An_alert_of_its_group_about_the_shot_it_heard_itself_still_brings_it_into_the_fight()
    {
        // It heard the shot that hit the sender at the same moment: the group's news is no newer, yet its awareness still
        // fills toward the sender's, and the group takes it into combat.
        ArcAwareness sender = new(Profile);
        Vector3D shooter = new(3000, 0, 0);
        sender.Provoke(Player, shooter, s_wasp, 0);
        List<ArcAlertnessChange> changes = [];
        ArcAwareness receiver = new(Profile) { Changed = changes.Add };
        receiver.Hear(Player, shooter, s_wasp, ArcSense.Gunshot, 0);
        receiver.Receive(Assert.IsType<ArcGroupAlert>(sender.Share(0)), s_wasp, 0.2);
        (_, double? combat) = Watch(receiver, _ => Still(new Vector3D(-1500, 0, 0)), 6, start: 0.2);
        Assert.NotNull(combat);
        Assert.Equal([ArcSense.Gunshot, ArcSense.Group], changes.Select(change => change.Cause.Sense));
        Assert.Equal(ArcAiState.Combat, changes[^1].To);
    }

    [Fact]
    public void A_loud_thing_the_world_does_turns_it_alert_with_nobody_to_target_until_it_would_have_drained()
    {
        List<ArcAlertnessChange> changes = [];
        ArcAwareness wasp = new(Profile) { Changed = changes.Add };
        double range = Profile.Hearing.WorldNoises.Of(ArcWorldNoise.ElevatorCall);
        wasp.HearWorld(ArcWorldNoise.ElevatorCall, new Vector3D(-(range + 100), 0, 0), s_wasp, 0);
        Assert.Empty(changes);

        Vector3D elevator = new(0, range - 500, 0);
        wasp.HearWorld(ArcWorldNoise.ElevatorCall, elevator, s_wasp, 0);
        Assert.True(Assert.Single(changes) is { To: ArcAiState.Alert, ToTarget: 0, Cause: { Sense: ArcSense.WorldNoise, Name: "world-elevator-call", Angle: > 89.9 and < 90.1 } });
        Assert.Equal(new ArcPerception(ArcAiState.Alert, 0, null, false, null, double.NegativeInfinity, elevator, true), wasp.Perception);

        // Nothing more: alert for its hold and the time an alert awareness takes to drain, then idle, and soon it forgets the noise.
        ArcAlertnessProfile alertness = Profile.Alertness;
        double fades = alertness.HoldSeconds + (alertness.AlertAwareness / alertness.DecayPerSecond);
        (double? alert, _) = Watch(wasp, _ => Still(new Vector3D(-20000, 0, 0)), fades - 0.2);
        Assert.Equal((Look, ArcAiState.Alert), (alert!.Value, wasp.Alertness));
        Watch(wasp, _ => Still(new Vector3D(-20000, 0, 0)), 3, start: fades - 0.2);
        Assert.Equal(ArcAiState.Idle, wasp.Alertness);
        Assert.Equal(ArcSense.Decay, changes[^1].Cause.Sense);
        Assert.Null(wasp.Perception.Stimulus);
    }

    [Fact]
    public void What_calls_it_from_afar_keeps_it_on_its_way_for_as_long_as_the_call_says()
    {
        const double Called = 40;
        List<ArcAlertnessChange> changes = [];
        ArcAwareness wasp = new(Profile) { Changed = changes.Add };
        Vector3D place = new(0, 25000, 0);
        wasp.Follow(place, Called, s_wasp, 0);
        Assert.True(Assert.Single(changes) is { To: ArcAiState.Alert, ToTarget: 0, Cause: { Sense: ArcSense.Called, Name: "called" } });
        Assert.Equal((place, true), (wasp.Perception.Stimulus!.Value, wasp.Perception.Investigate));

        double fades = Called + Profile.Alertness.HoldSeconds + (Profile.Alertness.AlertAwareness / Profile.Alertness.DecayPerSecond);
        Watch(wasp, _ => Still(new Vector3D(-20000, 0, 0)), fades - 0.2);
        Assert.Equal((ArcAiState.Alert, place), (wasp.Alertness, wasp.Perception.Stimulus!.Value));
        Watch(wasp, _ => Still(new Vector3D(-20000, 0, 0)), 3, start: fades - 0.2);
        Assert.Equal((ArcAiState.Idle, null), (wasp.Alertness, wasp.Perception.Stimulus));
    }
}
