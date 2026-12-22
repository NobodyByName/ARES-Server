using Ares.Common.Game.Enemies;
using Ares.Raid.World.Actors;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World;

/// <summary>What turns the Wasps around a fight alert: shots nearby, hits on their neighbours, their group, and loud things the world does.</summary>
public sealed class ArcAlarmTests
{
    private const double Step = 0.1;
    private const ulong Player = 0x5151;

    private static ArcAwarenessProfile Awareness => TestGameData.Raid.ArcAwareness[Arcs.Wasp];

    [Fact]
    public void A_shot_within_its_target_range_turns_a_wasp_alert_at_once_and_a_farther_one_only_makes_it_look()
    {
        WorldArcs arcs = Raid();
        Vector3D at = new(0, 0, 1000);
        WorldArc near = arcs.Spawn(Arcs.Wasp, at, default)!;
        WorldArc far = arcs.Spawn(Arcs.Wasp, at with { X = 4000 }, default)!;
        Vector3D shooter = new(-4000, 0, 0);
        arcs.HearShot(Player, shooter, GunshotLoudness.Ordinary, 1);
        Assert.Equal((ArcAiState.Alert, Player), (arcs.AiState(near).Alertness, arcs.AiState(near).Target));
        Assert.Equal((ArcAiState.Idle, 0UL), (arcs.AiState(far).Alertness, arcs.AiState(far).Target));
        Assert.Equal(shooter, arcs.Perception(far).Stimulus);
        ArcAlertnessLogEntry alerted = Assert.Single(arcs.AlertnessEvents);
        Assert.Equal((near.Index, "gunshot", "alert"), (alerted.Arc, alerted.Change.Cause.Name, ArcAlertnessChange.Name(alerted.Change.To)));

        // It flies over to look: engaged at once, investigating where the shot came from.
        Run(arcs, 1, 3);
        Assert.Equal(ArcEngagedMode.Investigate, arcs.EngagedFlight(near)?.Mode);
    }

    [Fact]
    public void A_hit_on_a_wasp_brings_the_wasps_near_it_of_any_group_to_alert_toward_the_shooter()
    {
        WorldArcs arcs = Raid();
        Vector3D at = new(0, 0, 1000);
        WorldArc hit = arcs.Spawn(Arcs.Wasp, at, default)!;
        WorldArc neighbour = arcs.Spawn(Arcs.Wasp, at with { Y = Awareness.Distress.Range - 500 }, default)!;
        WorldArc distant = arcs.Spawn(Arcs.Wasp, at with { Y = -(Awareness.Distress.Range + 500) }, default)!;
        // Shot from 80 m: beyond the reach of its shot, so only the distress tells the neighbour.
        Vector3D shooter = new(8000, 0, 0);
        arcs.Provoke(hit, Player, shooter, 2);
        Assert.Equal(ArcAiState.Combat, arcs.AiState(hit).Alertness);
        Assert.Equal((ArcAiState.Alert, Player), (arcs.AiState(neighbour).Alertness, arcs.AiState(neighbour).Target));
        Assert.Equal((shooter, shooter), (arcs.Perception(neighbour).LastKnownLocation, arcs.Perception(neighbour).Stimulus));
        Assert.Equal((ArcAiState.Idle, 0UL), (arcs.AiState(distant).Alertness, arcs.AiState(distant).Target));
        Assert.Equal("distress", arcs.AlertnessEvents.Single(entry => entry.Arc == neighbour.Index).Change.Cause.Name);

        // It comes over to help: it searches toward the shooter.
        Run(arcs, 2, 6);
        Assert.Equal(ArcEngagedMode.Search, arcs.EngagedFlight(neighbour)?.Mode);
        Assert.True(Distance(arcs.Pose(neighbour).Location, shooter) < Distance(at with { Y = Awareness.Distress.Range - 500 }, shooter) - 1000, "it closed in");
    }

    [Fact]
    public void A_wasp_in_combat_alerts_the_wasps_of_its_spawner_tens_of_metres_away_along_their_route()
    {
        // Three wasps of one Dam spawner fly its route until two of them are as far apart as group mates usually are (past
        // the distress range, within the share range).
        WorldArcs arcs = Raid();
        ArcSpawner spawner = TestGameData.Raid.ArcSpawners.First(item => item is { EnemyTable: "EGT_StaticWorld_WaspSingle", Routes.Count: 1 });
        ArcMovementProfile movement = TestGameData.Raid.ArcMovement[Arcs.Wasp];
        WorldArc[] mates = [.. Enumerable.Range(0, 3).Select(seed => arcs.Spawn(Arcs.Wasp, spawner, TestGameData.Dam.SplinePaths, movement, null, 11 + seed)!)];
        (WorldArc Fighting, WorldArc Told)? pair = null;
        double time = 0;
        for (; time < 600 && pair is null; time += Step)
        {
            arcs.Advance(time);
            pair = (from first in mates
                    from second in mates
                    let apart = Distance(arcs.Pose(first).Location, arcs.Pose(second).Location)
                    where first.Index < second.Index && apart > Awareness.Distress.Range + 500 && apart < Awareness.GroupShare.Range - 1000
                    select ((WorldArc, WorldArc)?)(first, second)).FirstOrDefault();
        }

        Assert.NotNull(pair);
        (WorldArc fighting, WorldArc told) = pair.Value;
        double distance = Distance(arcs.Pose(fighting).Location, arcs.Pose(told).Location);
        Assert.InRange(distance, 3000, Awareness.GroupShare.Range);
        Vector3D shooter = arcs.Pose(fighting).Location with { Z = arcs.Pose(fighting).Location.Z - 500 };
        arcs.Provoke(fighting, Player, shooter, time);
        double? alerted = null;
        for (double end = time + 3; time < end && alerted is null; time += Step)
        {
            arcs.Advance(time);
            alerted = arcs.AiState(told).Alertness >= ArcAiState.Alert ? time : null;
        }

        Assert.NotNull(alerted);
        Assert.Equal("group", arcs.AlertnessEvents.First(entry => entry.Arc == told.Index && entry.Change.To >= ArcAiState.Alert).Change.Cause.Name);
        Assert.Equal(Player, arcs.AiState(told).Target);
    }

    [Fact]
    public void A_called_elevator_turns_the_wasps_within_its_range_alert_and_they_fly_over_to_look()
    {
        ScriptedPlayer session = new();
        session.Possess();
        (uint frame, double time) = session.Settle(30, 100, session.Member.Spawn.Location);
        ExtractionPoint elevator = session.Raid.Extraction.Points[0];
        Vector3D at = elevator.Placement.Location;
        double range = Awareness.Hearing.WorldNoises.ElevatorCall;
        WorldArc near = session.Raid.Arcs.Spawn(Arcs.Wasp, at with { X = at.X + range - 1000, Z = at.Z + 1500 }, default)!;
        WorldArc far = session.Raid.Arcs.Spawn(Arcs.Wasp, at with { X = at.X - range - 1000, Z = at.Z + 1500 }, default)!;
        Assert.NotNull(session.Raid.ExtractionStates.Call(elevator.Index, TestGameData.CallButton, session.Member.Id, session.Raid.WorldSeconds(time)));
        for (double end = time + 10; time < end; time += 0.3)
        {
            session.Input(frame, frame + 3, position: session.Member.Spawn.Location);
            session.Service(time);
            frame += 3;
        }

        WorldArcs arcs = session.Raid.Arcs;
        Assert.Equal((ArcAiState.Alert, 0UL), (arcs.AiState(near).Alertness, arcs.AiState(near).Target));
        Assert.Equal(at, arcs.Perception(near).Stimulus);
        Assert.Equal(ArcAiState.Idle, arcs.AiState(far).Alertness);
        Assert.Equal("world-elevator-call", arcs.AlertnessEvents.First(entry => entry.Arc == near.Index).Change.Cause.Name);
        Assert.True(arcs.EngagedFlight(near)?.Mode is ArcEngagedMode.Investigate or ArcEngagedMode.Search, $"{arcs.EngagedFlight(near)?.Mode}");
        Assert.True(Distance(arcs.Pose(near).Location, at) < range - 2000, "it flies over");
    }

    // The raid's ARCs, with the player far beyond their senses.
    private static WorldArcs Raid()
    {
        ScriptedPlayer session = new();
        return new WorldArcs(session.Raid.State.Replication, session.Raid.Imports, TestGameData.Raid.ArcMovement, null, TestGameData.Raid.ArcDamage, 0,
            TestGameData.Raid.ArcAwareness)
        {
            Players = () => [new ArcSensedPlayer(Player, new Vector3D(-1e6, -1e6, 0), default, CharacterStance.Stand, false, LocoMode.Still, null)],
        };
    }

    private static void Run(WorldArcs arcs, double time, double seconds)
    {
        for (double end = time + seconds; time < end; time += Step)
        {
            arcs.Advance(time);
        }
    }

    private static double Distance(Vector3D a, Vector3D b) => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2) + Math.Pow(a.Z - b.Z, 2));
}
