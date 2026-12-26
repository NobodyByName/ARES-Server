using Ares.Structs.Game.Pings;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <content>The components pings need: each controller's ping manager, and the mesh of a pinged character.</content>
public sealed partial class WorldState
{
    // Made when a ping first needs them, so a raid without pings numbers its objects as before.
    private readonly Dictionary<ulong, ulong> _pingManagers = [];
    private readonly Dictionary<ulong, ulong> _meshes = [];

    /// <summary>Names the controller's ping manager, on which its client is given pings and asks for them.</summary>
    /// <param name="player">The player.</param>
    /// <returns>The exports and the component's id.</returns>
    public (ObjectExports Exports, ulong Guid) PingManagerExports(WorldPlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);
        ulong manager = Named(_pingManagers, player.Controller);
        return (new ObjectExports([
            new DynamicActorExport(player.Controller),
            new StableSubobjectExport(manager, player.Controller, PingRequest.ComponentName, Replication.Catalog.Class(PingRequest.ComponentClass).Checksum),
        ]), manager);
    }

    /// <summary>The controller's ping manager, once <see cref="PingManagerExports"/> named it.</summary>
    /// <param name="player">The player.</param>
    /// <returns>The component's id, or 0.</returns>
    public ulong PingManagerOf(WorldPlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);
        lock (_lock)
        {
            return _pingManagers.GetValueOrDefault(player.Controller);
        }
    }

    /// <summary>Names a character's mesh, which a ping on the character is attached to.</summary>
    /// <param name="player">The character's player.</param>
    /// <returns>The exports and the component's id.</returns>
    public (ObjectExports Exports, ulong Guid) MeshExports(WorldPlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);
        ulong mesh = Named(_meshes, player.Pawn);
        return (new ObjectExports([new DynamicActorExport(player.Pawn), new StableSubobjectExport(mesh, player.Pawn, ZiplineDefaultMembers.CharacterMesh, 0)]), mesh);
    }

    private ulong Named(Dictionary<ulong, ulong> components, ulong actor)
    {
        lock (_lock)
        {
            if (components.TryGetValue(actor, out ulong component))
            {
                return component;
            }

            component = Next();
            components[actor] = component;
            return component;
        }
    }
}
