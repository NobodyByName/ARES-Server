using Ares.Raid.World.Replication;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>What clients are sent about an ARC's shell that bursts and about its grenades (see <see cref="ArcGrenades"/>).</summary>
public static class ArcGrenadeBunches
{
    /// <summary>Opens the channel of one: spawns it where it is, its body simulated.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="body">The shell or grenade.</param>
    /// <param name="archetype">Static id of its class default.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <param name="named">Whether the client has the ARC that fired it, so that it can be named.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch OpenBunch(ReplicationContext replication, WorldMissile body, ulong archetype, int channel, int sequence, bool named)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(body);
        Dictionary<string, object?> values = new()
        {
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
            [PropertyNames.ReplicatedMovement] = Movement(body),
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.MyRepCollisionEnabled] = ArcGrenades.CollisionEnabled,
            [PropertyNames.MyRepCollisionProfile] = new NetworkName(ArcGrenades.CollisionProfile, 0),
            [PropertyNames.MyRepSimulatePhysics] = true,
        };
        if (named)
        {
            values[PropertyNames.Instigator] = body.Arc.Guid;
        }

        ActorContentBlock actor = replication.Encode(Class(body), values, new Dictionary<ulong, string> { [body.Arc.Guid] = Arcs.ActorClass });
        ActorSpawn spawn = new(body.Guid, archetype, 0, body.Location, body.Rotation) { Velocity = body.Velocity == default ? null : body.Velocity };
        return new ActorInitialization(spawn, null, [actor]).ToBunch(channel, sequence, []);
    }

    /// <summary>The movement of one now.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="body">The shell or grenade.</param>
    /// <param name="channel">Channel index.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch MovementBunch(ReplicationContext replication, WorldMissile body, int channel)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(body);
        return Bunches.Actor(channel, replication.Encode(Class(body), new Dictionary<string, object?> { [PropertyNames.ReplicatedMovement] = Movement(body) }));
    }

    /// <summary>Tells a client that a grenade hopped.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="channel">Channel index.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch HopBunch(ReplicationContext replication, int channel)
    {
        ArgumentNullException.ThrowIfNull(replication);
        return Bunches.Actor(channel, replication.Calls().Call(ArcGrenades.GrenadeClass, ArcGrenades.Hop, new Dictionary<string, object?>(), RpcDirection.Multicast));
    }

    /// <summary>Tells a client that one burst or exploded, for it to show that.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="body">The shell or grenade, at its end.</param>
    /// <param name="channel">Channel index.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch EndBunch(ReplicationContext replication, WorldMissile body, int channel)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(body);
        ulong reason = body.Exploded ? ArcGrenades.Exploded : ArcGrenades.Burst;
        return Bunches.Actor(channel, replication.Calls().Call(Class(body), ArcGrenades.Destroy,
            new Dictionary<string, object?> { [PropertyNames.DestructionTriggerType] = reason }, RpcDirection.Multicast));
    }

    private static string Class(WorldMissile body) => body.IsGrenade ? ArcGrenades.GrenadeClass : ArcGrenades.ShellClass;

    private static RepMovement Movement(WorldMissile body) => new(body.Location, body.Rotation) { LinearVelocity = body.Velocity, RepPhysics = true };
}
