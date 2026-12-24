using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>What clients are sent about an ARC's missile (see <see cref="ArcMissiles"/>).</summary>
public static class ArcMissileBunches
{
    // The socket the client starts the missile's trail from, on the ARC that fired it.
    private const ushort MuzzleSocket = 4;

    /// <summary>
    /// Names a missile's prediction component. Send it just before the open, whose content already refers to it: the
    /// missile may hit before anything sent after the open gets there.
    /// </summary>
    /// <param name="missile">The missile.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch ComponentExportBunch(WorldMissile missile)
    {
        ArgumentNullException.ThrowIfNull(missile);
        ObjectExports exports = new([
            new DynamicActorExport(missile.Guid),
            new StableSubobjectExport(missile.Prediction, missile.Guid, ArcMissiles.PredictionComponent, ArcMissiles.PredictionExportChecksum),
        ]);
        return Bunches.Exports(exports, [missile.Prediction]);
    }

    /// <summary>
    /// Opens a missile's channel: spawns it where it is, flying as it does, and gives its prediction component what the
    /// client flies it by.
    /// </summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="missile">The missile.</param>
    /// <param name="archetype">Static id of its class default.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <param name="named">Whether the client has the ARC that fired it, so the missile can name it as its owner.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch OpenBunch(ReplicationContext replication, WorldMissile missile, ulong archetype, int channel, int sequence, bool named)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(missile);
        Dictionary<string, object?> values = new()
        {
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
            [PropertyNames.ReplicatedMovement] = Movement(missile),
            [PropertyNames.Role] = (ulong)NetRole.Authority,
        };
        if (named)
        {
            values[PropertyNames.Owner] = missile.Arc.Guid;
            values[PropertyNames.Instigator] = missile.Arc.Guid;
        }

        ActorContentBlock actor = replication.Encode(ArcMissiles.ActorClass, values, new Dictionary<ulong, string> { [missile.Arc.Guid] = Arcs.ActorClass });
        ActorSpawn spawn = new(missile.Guid, archetype, 0, missile.Location, missile.Rotation)
        {
            Scale = ArcMissiles.Scale,
            Velocity = missile.Velocity == default ? null : missile.Velocity,
        };
        Vector3D initial = new(missile.InitialVelocity.X, missile.InitialVelocity.Y, missile.InitialVelocity.Z);
        return new ActorInitialization(spawn, null, [actor])
        {
            Components = [new StableSubobjectContent(missile.Prediction, new MissilePrediction(MuzzleSocket, initial).ToBlock())],
        }.ToBunch(channel, sequence, []);
    }

    /// <summary>A missile's movement now. The one after it ended has no speed, which stops it on the client and shows its explosion.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="missile">The missile.</param>
    /// <param name="channel">Channel index.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch MovementBunch(ReplicationContext replication, WorldMissile missile, int channel)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(missile);
        return Bunches.Actor(channel, replication.Encode(ArcMissiles.ActorClass, new Dictionary<string, object?> { [PropertyNames.ReplicatedMovement] = Movement(missile) }));
    }

    private static RepMovement Movement(WorldMissile missile) => new(missile.Location, missile.Rotation) { LinearVelocity = missile.Velocity };
}
