using Ares.Raid.World.Replication;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// What clients are sent about player-placed ziplines (<see cref="WorldPlacedZiplines"/>), reusing
/// <see cref="ZiplineCatalog.Interaction"/> just like <see cref="LaunchedZiplines"/>.
/// </summary>
public sealed class PlacedZiplineBunches
{
    // Static ids of the classes' defaults: clear of BarricadeBunches (0x3DF901).
    private const ulong FirstExportGuid = 0x3DFA01;

    // Dynamic ids, clear of BarricadeBunches (0x41000000), MineBunches (0x3F000000) and LaunchedZiplines (0x372000).
    private const ulong FirstGuid = 0x42000000;
    private const ulong GuidStride = 8;
    private const ulong InteractionOffset = 2;
    private const ulong SceneRootOffset = 4;
    private const ulong PromptOffset = 6;

    private readonly ReplicationContext _replication;
    private readonly Dictionary<string, ulong> _archetypes = new(StringComparer.Ordinal);
    private readonly ObjectExports _exports;

    /// <summary>Names the classes of the player-placed ziplines.</summary>
    /// <param name="replication">Replication context (knows the interaction-state enum).</param>
    /// <param name="definitions">The deployable zipline definitions.</param>
    public PlacedZiplineBunches(ReplicationContext replication, IEnumerable<DeployableZiplineDefinition> definitions)
    {
        _replication = replication ?? throw new ArgumentNullException(nameof(replication));
        ArgumentNullException.ThrowIfNull(definitions);
        List<StaticObjectExport> records = [];
        foreach (string path in definitions.Select(d => d.ActorClass).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            int dot = path.LastIndexOf('.');
            ulong package = FirstExportGuid + (2 * (ulong)records.Count);
            records.Add(new StaticObjectExport(package, 0, path[..dot], 0, false));
            ulong archetype = FirstExportGuid + (2 * (ulong)records.Count);
            records.Add(new StaticObjectExport(archetype, package, $"Default__{path[(dot + 1)..]}", 0, false));
            _archetypes[path] = archetype;
        }

        _exports = new ObjectExports(records);
    }

    /// <summary>The actor of a placed zipline.</summary>
    /// <param name="index">Index of the line.</param>
    /// <returns>Its dynamic id.</returns>
    public static ulong Guid(int index) => FirstGuid + (GuidStride * (ulong)index);

    /// <summary>The interaction that attaches a character to a placed zipline.</summary>
    /// <param name="index">Index of the line.</param>
    /// <returns>Its id.</returns>
    public static ulong AttachInteraction(int index) => Guid(index) + InteractionOffset;

    /// <summary>The placed zipline a client names by one of its ids.</summary>
    /// <param name="guid">Object id.</param>
    /// <param name="interaction">Whether the id is that of its attach interaction instead of its actor.</param>
    /// <returns>Index of the line if valid; null for another object.</returns>
    public static int? IndexOf(ulong guid, bool interaction) =>
        guid >= FirstGuid && !NetGuid.IsStatic(guid) && (guid - FirstGuid) % GuidStride == (interaction ? InteractionOffset : 0) && (guid - FirstGuid) / GuidStride is <= int.MaxValue and var index
            ? (int)index
            : null;

    /// <summary>The class default of a placed zipline, which a client needs before the actor.</summary>
    /// <param name="line">The line.</param>
    /// <returns>Its static id.</returns>
    public ulong Archetype(RaidPlacedZipline line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return _archetypes[line.Definition.ActorClass];
    }

    /// <summary>Exports class defaults by name; the client loads them.</summary>
    /// <param name="archetype">The class default (<see cref="Archetype"/>).</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch ExportBunch(ulong archetype) => Bunches.Exports(_exports, [archetype]);

    /// <summary>Opens a placed zipline's channel: spawns it at its start anchor.</summary>
    /// <param name="line">The line.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch OpenBunch(RaidPlacedZipline line, int channel, int sequence)
    {
        ArgumentNullException.ThrowIfNull(line);
        ActorContentBlock content = _replication.Encode(ZiplineClasses.LineReplicationClass, new Dictionary<string, object?>
        {
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
        });
        return new ActorInitialization(new ActorSpawn(Guid(line.Index), Archetype(line), 0, line.Start, line.Rotation), null, [content])
            .ToBunch(channel, sequence, []);
    }

    /// <summary>Names a placed zipline's components.</summary>
    /// <param name="index">Index of the line.</param>
    /// <returns>The bunch.</returns>
    public static ChannelBunch ComponentExportBunch(int index)
    {
        ulong line = Guid(index);
        ObjectExports exports = new([
            new DynamicActorExport(line),
            new StableSubobjectExport(line + InteractionOffset, line, ZiplineClasses.AttachInteraction, 0),
            new StableSubobjectExport(line + SceneRootOffset, line, ZiplineClasses.DefaultSceneRoot, 0),
            new StableSubobjectExport(line + PromptOffset, line, ZiplineClasses.InteractionProxyObject, 0),
        ]);
        return Bunches.Exports(exports, [line + InteractionOffset, line + SceneRootOffset, line + PromptOffset]);
    }

    /// <summary>A placed zipline's attach interaction: idle while standing, disabled once removed.</summary>
    /// <param name="line">The line.</param>
    /// <param name="channel">Channel index.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch InteractionBunch(RaidPlacedZipline line, int channel)
    {
        ArgumentNullException.ThrowIfNull(line);
        CurrentInteractionState state = line.Stands ? CurrentInteractionState.Idle : CurrentInteractionState.Disabled;
        return Bunches.Actor(channel, new StableSubobjectContent(AttachInteraction(line.Index),
            ZiplineCatalog.Interaction(_replication, Guid(line.Index) + SceneRootOffset, Guid(line.Index) + PromptOffset, state)).Write);
    }
}
