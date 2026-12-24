using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The two actors that show clients a raid's Frigate (<see cref="RoundFrigate"/>): the round's own, which has them load the
/// ship's level and tells them when the ship arrives, and the one that flies the ship down.
/// </summary>
public sealed partial class WorldState
{
    /// <summary>The actor that brings the Frigate, with its channel; null in a round without it.</summary>
    public (int Channel, ulong Guid)? FrigateManager { get; private set; }

    /// <summary>The actor that flies the Frigate down, with its channel; null in a round without it.</summary>
    public (int Channel, ulong Guid)? FrigateDescent { get; private set; }

    /// <summary>
    /// What <see cref="FrigateManager"/> tells a client first: the level to load, right where the ship will stay, and the
    /// times of its arrival. A client hides the ship until then. One that joins after the landing has to learn of it
    /// here, or it would keep the ship's parts hidden.
    /// </summary>
    /// <param name="frigate">The Frigate; the raid has started.</param>
    /// <param name="landed">Whether the ship has come down.</param>
    /// <returns>The actor's content.</returns>
    public ActorContentBlock FrigateArrivalContent(RoundFrigate frigate, bool landed)
    {
        ArgumentNullException.ThrowIfNull(frigate);
        Rotator heading = new(0, frigate.Pose.Yaw, 0);
        Dictionary<string, object?> values = new()
        {
            [PropertyNames.ServerFrigateEntryTime] = (float)Entry(frigate),
            [PropertyNames.ServerFrigateSpawnDuration] = (float)frigate.DescentSeconds,
            [$"{PropertyNames.EntryLandingTransform}.{PropertyNames.Rotation}"] = ArcHoverMath.FromRotator(heading),
            [$"{PropertyNames.EntryLandingTransform}.{PropertyNames.Translation}"] = frigate.Pose.Location,
            [$"{PropertyNames.EntryLandingTransform}.{PropertyNames.Scale3D}"] = new Vector3D(1, 1, 1),
            [PropertyNames.HasEntryLandingTransform] = true,
            [$"{PropertyNames.LevelStreamingData}.{PropertyNames.LevelStreamLocation}"] = frigate.Pose.Location,
            [$"{PropertyNames.LevelStreamingData}.{PropertyNames.LevelStreamRotation}"] = heading,
            [$"{PropertyNames.LevelStreamingData}.{PropertyNames.LevelName}"] = frigate.Level,
            [$"{PropertyNames.LevelStreamingData}.{PropertyNames.AssetPath}"] = frigate.LevelFile,
        };
        if (landed)
        {
            values[PropertyNames.HasFinishedEntryServer] = true;
        }

        return Replication.Encode(ClassPaths.FrigateRoundManager, values);
    }

    /// <summary>What <see cref="FrigateManager"/> tells the clients once the ship has come down.</summary>
    /// <returns>The actor's content.</returns>
    public ActorContentBlock FrigateLandedContent() =>
        Replication.Encode(ClassPaths.FrigateRoundManager, new Dictionary<string, object?> { [PropertyNames.HasFinishedEntryServer] = true });

    /// <summary>
    /// <see cref="FrigateDescent"/> as it opens on a client that has the ship's level: it stands where the ship will stay,
    /// and each client works out from the times where on its way down the ship is.
    /// </summary>
    /// <param name="frigate">The Frigate; the raid has started.</param>
    /// <returns>The world actor.</returns>
    public SpawnedWorldActor FrigateDescentActor(RoundFrigate frigate)
    {
        ArgumentNullException.ThrowIfNull(frigate);
        (int channel, ulong guid) = FrigateDescent ?? throw new InvalidOperationException("The round brings no Frigate");
        double entry = Entry(frigate);
        Rotator heading = new(0, frigate.Pose.Yaw, 0);
        ActorContentBlock content = Replication.Encode(ClassPaths.MultiStageSpawnOrchestrator, new Dictionary<string, object?>
        {
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
            [$"{PropertyNames.OrchestrationInfo}.{PropertyNames.ActorOrchestratedAround}"] = _imports.FrigateShip,
            [$"{PropertyNames.OrchestrationInfo}.{PropertyNames.StartTime}"] = entry,
            [$"{PropertyNames.OrchestrationInfo}.{PropertyNames.CompleteTime}"] = entry + frigate.DescentSeconds,
            [$"{PropertyNames.OrchestrationInfo}.{PropertyNames.FinalSpawnRotation}"] = heading,
            [$"{PropertyNames.OrchestrationInfo}.{PropertyNames.IsSpawning}"] = true,
            [$"{PropertyNames.OrchestrationInfo}.{PropertyNames.OwnsActor}"] = true,
        }, new Dictionary<ulong, string> { [_imports.FrigateShip] = ClassPaths.Actor });
        return new SpawnedWorldActor(channel, guid, _imports.FrigateDescent, [_imports.FrigateShip], [content])
        {
            Location = frigate.Pose.Location,
            Rotation = heading,
        };
    }

    private static double Entry(RoundFrigate frigate) => frigate.EntersAt ?? throw new InvalidOperationException("The raid has not started");
}
