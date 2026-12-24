using Ares.Raid.World.Enemies;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World;

/// <summary>What a Wasp reports of each change of its alertness or target, how far it keeps track of a target, and what it knows of where an unseen player is.</summary>
public sealed partial class ArcAwarenessTests
{
    [Fact]
    public void Each_change_of_alertness_or_target_is_reported_once_with_what_caused_it()
    {
        // Standing 10 m in front: seen, so a target, then alert, then combat, each by sight, straight ahead, in the open.
        List<ArcAlertnessChange> seen = [];
        Watch(new ArcAwareness(Profile) { Changed = seen.Add }, _ => Still(new Vector3D(1000, 0, 0)), 10);
        Assert.Equal([(ArcAiState.Idle, ArcAiState.Idle, 0UL, Player), (ArcAiState.Idle, ArcAiState.Alert, Player, Player), (ArcAiState.Alert, ArcAiState.Combat, Player, Player)],
            seen.Select(change => (change.From, change.To, change.FromTarget, change.ToTarget)));
        Assert.All(seen, change => Assert.True(change.Cause is { Sense: ArcSense.Sight, Player: Player, Angle: 0, Clearness: 1, Distance: > 1050 and < 1070 }));
        Assert.True(seen[0].Awareness < 53 && seen[1].Awareness >= 53 && seen[2].Awareness == ArcAiState.FullAwareness);

        // Point-blank: one change, straight into combat.
        List<ArcAlertnessChange> instant = [];
        Watch(new ArcAwareness(Profile) { Changed = instant.Add }, _ => Still(new Vector3D(300, 0, 0)), 1);
        ArcAlertnessChange identified = Assert.Single(instant);
        Assert.Equal((ArcAiState.Idle, ArcAiState.Combat, ArcSense.Instant, Look), (identified.From, identified.To, identified.Cause.Sense, identified.Clock));

        // Walking 10 m behind: a target and then alert by its steps, from behind; once out of earshot, idle and no target by decay.
        List<ArcAlertnessChange> heard = [];
        ArcAwareness listener = new(Profile) { Changed = heard.Add };
        Watch(listener, _ => Moving(new Vector3D(-1000, 0, 0), new Vector3D(0, Walk, 0), LocoMode.Walking), 2);
        Watch(listener, _ => Still(new Vector3D(-3000, 0, 0)), 30, start: 2);
        Assert.Equal([ArcSense.StepWalk, ArcSense.StepWalk, ArcSense.Decay, ArcSense.Decay], heard.Select(change => change.Cause.Sense));
        Assert.Equal([ArcAiState.Idle, ArcAiState.Alert, ArcAiState.Idle, ArcAiState.Idle], heard.Select(change => change.To));
        Assert.Equal((0UL, Player, 0UL), (heard[0].FromTarget, heard[0].ToTarget, heard[^1].ToTarget));
        Assert.True(heard[0].Cause is { Angle: > 179.9, Clearness: null, Distance: > 1100 and < 1130 });
    }

    [Fact]
    public void A_hit_a_group_alert_and_a_near_shot_are_reported_as_such_a_near_shot_turns_it_alert_and_a_far_shot_only_makes_it_look()
    {
        List<ArcAlertnessChange> changes = [];
        ArcAwareness hit = new(Profile) { Changed = changes.Add };
        hit.Provoke(Player, new Vector3D(3000, 0, 0), s_wasp, 4);
        ArcAlertnessChange provoked = Assert.Single(changes);
        Assert.Equal((ArcAiState.Idle, ArcAiState.Combat, Player, ArcSense.Hit, ArcAiState.FullAwareness, 4.0),
            (provoked.From, provoked.To, provoked.ToTarget, provoked.Cause.Sense, provoked.Awareness, provoked.Clock));

        changes.Clear();
        ArcAwareness told = new(Profile) { Changed = changes.Add };
        told.Receive(new ArcGroupAlert(Player, new Vector3D(0, 2000, 0), 200, 0), s_wasp, 0.5);
        Assert.True(Assert.Single(changes) is { From: ArcAiState.Idle, To: ArcAiState.Alert, ToTarget: Player, Cause: { Sense: ArcSense.Group, Angle: > 89.9 and < 90.1 } });

        // A shot from 100 m: it looks there, but does not learn who shot or where they are, and keeps looking for its hold time.
        changes.Clear();
        ArcAwareness far = new(Profile) { Changed = changes.Add };
        Vector3D distant = new(10000, 0, 0);
        far.Hear(Player, distant, s_wasp, ArcSense.Gunshot, 0);
        Assert.Equal(new ArcPerception(ArcAiState.Idle, 0, null, false, null, double.NegativeInfinity, distant, false), far.Perception);
        Watch(far, _ => Still(new Vector3D(-3000, 0, 0)), 9.5);
        Assert.Equal(distant, far.Perception.Stimulus);
        Watch(far, _ => Still(new Vector3D(-3000, 0, 0)), 1, start: 9.5);
        Assert.Equal((ArcPerception.None, 0), (far.Perception, changes.Count));

        // From 40 m: it turns alert at once, the shooter its target, last known where they shot from, close enough to fly to.
        ArcAwareness near = new(Profile) { Changed = changes.Add };
        Vector3D close = new(0, -4000, 0);
        near.Hear(Player, close, s_wasp, ArcSense.NearMiss, 0);
        Assert.True(Assert.Single(changes) is { From: ArcAiState.Idle, To: ArcAiState.Alert, ToTarget: Player, Cause: { Sense: ArcSense.NearMiss, Distance: > 4000 and < 4040 } });
        Assert.Equal(new ArcPerception(ArcAiState.Alert, Player, null, false, close, 0, close, true), near.Perception);
        Assert.Equal((int)Profile.Hearing.ShotAwareness, near.Awareness);
    }

    [Fact]
    public void In_combat_it_keeps_seeing_its_target_a_little_past_its_sight_but_not_farther()
    {
        // Shot by a player standing 40 m in front in the open: past its sight bands, but within its tracking range, so it
        // keeps them in sight and stays in combat as long as they stay there.
        ArcAwareness tracking = new(Profile);
        Vector3D feet = new(4000, 0, 0);
        tracking.Provoke(Player, feet, s_wasp, 0);
        Watch(tracking, _ => Still(feet), 20);
        Assert.Equal((ArcAiState.Combat, true, feet), (tracking.Alertness, tracking.Perception.TargetVisible, tracking.Perception.TargetLocation!.Value));

        // At 50 m it does not: combat ends once the hold is over.
        ArcAwareness lost = new(Profile);
        lost.Provoke(Player, new Vector3D(5000, 0, 0), s_wasp, 0);
        Assert.InRange(LeftCombat(lost, new Vector3D(5000, 0, 0), 20)!.Value, 10, 10.3);
        Assert.Null(lost.Perception.TargetLocation);
    }

    [Fact]
    public void Once_it_has_seen_a_player_what_it_hears_of_them_moves_only_its_stimulus_until_it_loses_them()
    {
        // Seen standing 10 m in front until identified; then they walk 12 m behind it: their steps give it something to
        // look at, but it still last knows them where it saw them, and it does not know where they are now.
        ArcAwareness wasp = new(Profile);
        Watch(wasp, _ => Still(new Vector3D(1000, 0, 0)), 8);
        Assert.Equal(ArcAiState.Combat, wasp.Alertness);
        Vector3D behind = new(-1200, 0, 0);
        Watch(wasp, _ => Moving(behind, new Vector3D(0, Walk, 0), LocoMode.Walking), 2, start: 8);
        Assert.True(wasp.Perception is { TargetVisible: false, TargetLocation: null, LastKnownLocation.X: 1000, Stimulus.X: -1200 });

        // Keeping still there until it has lost them (idle), then walking again: now the steps place them.
        Watch(wasp, _ => Still(behind), 30, start: 10);
        Assert.Equal(0, wasp.Awareness);
        Watch(wasp, _ => Moving(behind, new Vector3D(0, Walk, 0), LocoMode.Walking), 1, start: 40);
        Assert.Equal(behind, wasp.Perception.LastKnownLocation);
    }

    // Looks every 0.1 s at a player standing still for some seconds; when it left combat, null when it did not.
    private static double? LeftCombat(ArcAwareness wasp, Vector3D feet, double seconds)
    {
        for (int step = 1; step * Look <= seconds + 1e-9; step++)
        {
            wasp.Look(s_wasp, [Still(feet)], null, step * Look);
            if (wasp.Alertness < ArcAiState.Combat)
            {
                return step * Look;
            }
        }

        return null;
    }
}
