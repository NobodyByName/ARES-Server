using System.Collections.Immutable;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The lines of the map's zipline launchers as clients get them. The game's server spawns a line at the launcher's cannon,
/// attached to the launcher, and names the component of the launcher at which it ends; the client draws the cable between the
/// two. A line has the state of its launcher and is only there for a client that has the launcher.
/// </summary>
public sealed class LaunchedZiplines : ISpawnedActors<ZiplineLauncherState>
{
    // Dynamic ids, between the raider hatches' and those of the areas' loot values. Each line takes its actor id and those of its
    // components after it.
    private const ulong FirstGuid = 0x372000;
    private const ulong GuidStride = 8;
    private const ulong InteractionOffset = 2;
    private const ulong SceneRootOffset = 4;
    private const ulong PromptOffset = 6;

    private readonly ReplicationContext _replication;
    private readonly ImmutableArray<ActivatableZiplinePlacement> _launchers;
    private readonly ulong[] _parents;
    private readonly ulong[] _ends;
    private readonly ulong[] _archetypes;

    /// <summary>Names the launchers' lines.</summary>
    /// <param name="replication">Replication context (knows the interaction enum).</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="launchers">The map's launchers.</param>
    /// <param name="actors">Their actor ids.</param>
    internal LaunchedZiplines(ReplicationContext replication, MapPaths paths, ImmutableArray<ActivatableZiplinePlacement> launchers, ulong[] actors)
    {
        _replication = replication;
        _launchers = launchers;
        _parents = actors;
        _ends = [.. actors.Select(actor => paths.MapObject(actor, ZiplineClasses.LineEnd))];
        _archetypes = [.. launchers.Select(launcher => Archetype(launcher.LineClass ?? ZiplineClasses.LauncherLinePackage))];

        return;

        // Found, never loaded: the launchers' class refers to the lines' classes, so a client that has a launcher has them.
        ulong Archetype(string package) => paths.MapObject(paths.MapObject(0, package), $"Default__{package[(package.LastIndexOf('/') + 1)..]}_C");
    }

    /// <summary>The actor of a launcher's line.</summary>
    /// <param name="launcher">Launcher index.</param>
    /// <returns>Its dynamic id.</returns>
    public static ulong Guid(int launcher) => FirstGuid + (GuidStride * (ulong)launcher);

    /// <summary>The interaction that attaches a character to a launcher's line.</summary>
    /// <param name="launcher">Launcher index.</param>
    /// <returns>Its id.</returns>
    public static ulong AttachInteraction(int launcher) => Guid(launcher) + InteractionOffset;

    /// <summary>The launcher whose line an attach interaction belongs to.</summary>
    /// <param name="interaction">Interaction id.</param>
    /// <returns>The launcher, or null when it is none of a launcher's line.</returns>
    public int? Find(ulong interaction)
    {
        ulong first = AttachInteraction(0);
        return interaction >= first && (interaction - first) % GuidStride == 0 && (interaction - first) / GuidStride < (ulong)_launchers.Length
            ? (int)((interaction - first) / GuidStride)
            : null;
    }

    /// <summary>The line of a launcher, for a ride.</summary>
    /// <param name="launcher">Launcher index.</param>
    /// <returns>The line from the launcher's cannon to its anchor; nothing on it throws riders off.</returns>
    public ZiplineLine Line(int launcher) =>
        ZiplineLine.Between(_launchers[launcher].LineStart, _launchers[launcher].LineEnd, default, [], ZiplineClasses.LaunchedThresholdHome);

    /// <summary>What a client must know to get a line: its class default and the component of the launcher it ends at.</summary>
    /// <param name="launcher">Launcher index.</param>
    /// <returns>The static ids.</returns>
    public IReadOnlyList<ulong> Needs(int launcher) => [_archetypes[launcher], _ends[launcher]];

    /// <inheritdoc />
    /// <remarks>None: a client got them with the launcher (<see cref="ZiplineLauncherCatalog.ExportBunches"/>).</remarks>
    IReadOnlyList<ChannelBunch> ISpawnedActors<ZiplineLauncherState>.ExportBunches() => [];

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int actor, int channel, int sequence, ZiplineLauncherState state)
    {
        const string Attachment = PropertyNames.AttachmentReplication;
        ActivatableZiplinePlacement launcher = _launchers[actor];
        ulong parent = _parents[actor];
        ulong end = _ends[actor];
        Vector3D offset = (Double3.From(launcher.LineStart) - Double3.From(launcher.Location)).ToVector3D();
        ActorContentBlock content = _replication.Encode(ZiplineClasses.LineReplicationClass, new Dictionary<string, object?>
        {
            [PropertyNames.Role] = (ulong)NetRole.Authority,
            [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,

            // The client applies the whole attachment, so it has to give the line the place and rotation it is spawned with.
            [$"{Attachment}.{PropertyNames.AttachParent}"] = parent,
            [$"{Attachment}.{PropertyNames.LocationOffset}"] = launcher.Rotation.Unrotate(offset),
            [$"{Attachment}.{PropertyNames.RelativeScale3D}"] = Vector3D.One,
            [$"{Attachment}.{PropertyNames.RotationOffset}"] = ArcHoverMath.ToRotator(ArcHoverMath.Inverse(ArcHoverMath.FromRotator(launcher.Rotation))),
            [PropertyNames.EndAttachmentComponent] = end,
            [PropertyNames.EndAttachmentActor] = parent,
        }, new Dictionary<ulong, string> { [parent] = ClassPaths.Actor, [end] = ClassPaths.SceneComponent });
        return new ActorInitialization(new ActorSpawn(Guid(actor), _archetypes[actor], 0, launcher.LineStart), null, [content]).ToBunch(channel, sequence, [parent, end]);
    }

    /// <inheritdoc />
    public ChannelBunch ComponentExportBunch(int actor)
    {
        ulong line = Guid(actor);
        ObjectExports exports = new([
            new DynamicActorExport(line),
            new StableSubobjectExport(line + InteractionOffset, line, ZiplineClasses.AttachInteraction, 0),
            new StableSubobjectExport(line + SceneRootOffset, line, ZiplineClasses.DefaultSceneRoot, 0),
            new StableSubobjectExport(line + PromptOffset, line, ZiplineClasses.InteractionProxyObject, 0),
        ]);
        return Bunches.Exports(exports, [line + InteractionOffset, line + SceneRootOffset, line + PromptOffset]);
    }

    /// <inheritdoc />
    public ChannelBunch ComponentBunch(int actor, int channel, ZiplineLauncherState state) => Bunches.Actor(channel, new StableSubobjectContent(AttachInteraction(actor),
        ZiplineCatalog.Interaction(_replication, Guid(actor) + SceneRootOffset, Guid(actor) + PromptOffset, CurrentInteractionState.Idle)).Write);

    /// <inheritdoc />
    /// <remarks>Never one: a line stays as it is.</remarks>
    public ChannelBunch? UpdateBunch(int actor, int channel, ZiplineLauncherState shown, ZiplineLauncherState state) => null;
}
