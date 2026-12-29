using Ares.Common.GameData;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>A placed rideable zipline with its exported ids.</summary>
/// <param name="Index">Index in the map's lines (<see cref="MapData.ZiplineLines"/>).</param>
/// <param name="Cell">World Partition cell package holding the line.</param>
/// <param name="Guid">The line actor.</param>
/// <param name="AttachInteraction">Its attach interaction component.</param>
/// <param name="SceneRoot">Its root component, which the attach interaction is attached to.</param>
/// <param name="PromptProxy">Its component that carries the attach prompt.</param>
public sealed record PlacedZipline(int Index, string Cell, ulong Guid, ulong AttachInteraction, ulong SceneRoot, ulong PromptProxy);

/// <summary>
/// The map's rideable ziplines. The client loads them with their World Partition cells; their attach interaction stays
/// unusable until the server replicates its state, so the server references each line by its map path (cell package,
/// world, persistent level, actor and its named components) and opens its channel with the interaction idle, attached
/// to the line's root and prompting from its prompt component.
/// </summary>
public sealed class ZiplineCatalog
{
    private readonly ReplicationContext _replication;
    private readonly ObjectExports _exports;
    private readonly Dictionary<ulong, PlacedZipline> _byInteraction;

    /// <summary>Names the lines.</summary>
    /// <param name="replication">Replication context (knows the interaction-state enum).</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="map">The map's data: its lines.</param>
    public ZiplineCatalog(ReplicationContext replication, MapPaths paths, MapData map)
    {
        _replication = replication ?? throw new ArgumentNullException(nameof(replication));
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(map);
        Lines = [.. map.ZiplineLines.Select((placement, index) => Create(index, placement))];
        _byInteraction = Lines.ToDictionary(line => line.AttachInteraction);
        _exports = paths.Exports();

        return;

        PlacedZipline Create(int index, ZiplinePlacement placement)
        {
            ulong actor = paths.MapObject(paths.Level(placement.Cell), placement.Actor);
            return new PlacedZipline(index, placement.Cell, actor, paths.MapObject(actor, ZiplineClasses.AttachInteraction),
                paths.MapObject(actor, ZiplineClasses.DefaultSceneRoot), paths.MapObject(actor, ZiplineClasses.InteractionProxyObject));
        }
    }

    /// <summary>All lines.</summary>
    public IReadOnlyList<PlacedZipline> Lines { get; }

    /// <summary>The line an attach interaction belongs to.</summary>
    /// <param name="interaction">Interaction id.</param>
    /// <returns>The line, or null.</returns>
    public PlacedZipline? ByInteraction(ulong interaction) => _byInteraction.GetValueOrDefault(interaction);

    /// <summary>Exports the line with its cell and the three components its channel names.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch ExportBunch(PlacedZipline line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return Bunches.Exports(_exports, [line.AttachInteraction, line.SceneRoot, line.PromptProxy]);
    }

    /// <summary>Opens the line's channel with its attach interaction.</summary>
    /// <param name="line">The line.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <param name="state">State of the attach interaction.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch OpenBunch(PlacedZipline line, int channel, int sequence, CurrentInteractionState state)
    {
        ArgumentNullException.ThrowIfNull(line);
        ActorContentBlock actor = _replication.Encode(ZiplineClasses.LineReplicationClass, new Dictionary<string, object?>
        {
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
        });
        return new StaticActorInitialization(new StaticActorReference(line.Guid), [actor])
        {
            Components = [new StaticSubobjectContent(line.AttachInteraction, Interaction(_replication, line.SceneRoot, line.PromptProxy, state))],
        }.ToBunch(channel, sequence);
    }

    /// <summary>The content of a line's attach interaction: its state, its root attachment and its prompt component.</summary>
    /// <param name="replication">Replication context.</param>
    /// <param name="sceneRoot">The line's root component.</param>
    /// <param name="promptProxy">Its component that carries the attach prompt.</param>
    /// <param name="state">State of the interaction.</param>
    /// <returns>The content.</returns>
    internal static ActorContentBlock Interaction(ReplicationContext replication, ulong sceneRoot, ulong promptProxy, CurrentInteractionState state) =>
        replication.Encode(ClassPaths.StandardInteractionComponent, new Dictionary<string, object?>
        {
            [PropertyNames.AttachParent] = sceneRoot,
            [PropertyNames.CurrentInteractionState] = (ulong)state,
            [PropertyNames.ProxyPromptComponentOrStyle] = new ComponentOrStyle(promptProxy),
        }, new Dictionary<ulong, string> { [sceneRoot] = ClassPaths.SceneComponent, [promptProxy] = ClassPaths.SceneComponent });
}
