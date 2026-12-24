using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>What clients are sent about the fire a dead ARC leaves on the ground (see <see cref="ArcFirePatches"/>).</summary>
public static class ArcFirePatchBunches
{
    // Static ids of the patch's package and class default: clear of the other static ranges.
    private const ulong PackageGuid = 0x3DC001;

    private static readonly ObjectExports s_exports = new([
        new StaticObjectExport(PackageGuid, 0, ArcFirePatches.Archetype[..ArcFirePatches.Archetype.LastIndexOf('.')], 0, false),
        new StaticObjectExport(Archetype, PackageGuid, ArcFirePatches.Archetype[(ArcFirePatches.Archetype.LastIndexOf('.') + 1)..], 0, false),
    ]);

    /// <summary>Static id of the class default a patch spawns from.</summary>
    public const ulong Archetype = PackageGuid + 2;

    /// <summary>Names that class default.</summary>
    /// <returns>The bunch.</returns>
    public static ChannelBunch ExportBunch() => Bunches.Exports(s_exports, [Archetype]);

    /// <summary>Opens a patch's channel where its ARC died.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="patch">The patch.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <param name="named">Whether the client has the ARC that left it, so the patch can name it.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch OpenBunch(ReplicationContext replication, WorldFirePatch patch, int channel, int sequence, bool named)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(patch);
        Dictionary<string, object?> values = new()
        {
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
            [PropertyNames.ReplicatedMovement] = new RepMovement(patch.Location, patch.Rotation),
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.MyRepCollisionEnabled] = ArcFirePatches.CollisionEnabled,
        };
        if (named)
        {
            values[PropertyNames.Instigator] = patch.Arc.Guid;
        }

        ActorContentBlock actor = replication.Encode(ArcFirePatches.ActorClass, values, new Dictionary<ulong, string> { [patch.Arc.Guid] = Arcs.ActorClass });
        return new ActorInitialization(new ActorSpawn(patch.Guid, Archetype, 0, patch.Location, patch.Rotation), null, [actor]).ToBunch(channel, sequence, []);
    }

    /// <summary>Tells a client of one flame.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="flame">Where it is, in world centimetres.</param>
    /// <param name="channel">Channel index.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch FlameBunch(ReplicationContext replication, Vector3D flame, int channel)
    {
        ArgumentNullException.ThrowIfNull(replication);
        return Bunches.Actor(channel, replication.Calls().Call(ArcFirePatches.ActorClass, ArcFirePatches.AddFlame, ArcFirePatches.FlameAt(flame), RpcDirection.Multicast));
    }

    /// <summary>Tells a client that a patch burned out, right before its channel closes.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="channel">Channel index.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch EndBunch(ReplicationContext replication, int channel)
    {
        ArgumentNullException.ThrowIfNull(replication);
        return Bunches.Actor(channel, replication.Calls().Call(ArcFirePatches.ActorClass, FunctionNames.MulticastDestroyReason,
            new Dictionary<string, object?> { [PropertyNames.DestructionTriggerType] = ArcFirePatches.BurnedOut }, RpcDirection.Multicast));
    }
}
