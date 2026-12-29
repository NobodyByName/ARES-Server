using System.Collections.Immutable;
using Ares.Common.GameData;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The map's zipline launchers as clients get them. The map places them: a launcher and its interaction are named by their map
/// paths, and its channel opens with its state. The line it shoots out is an actor of its own (<see cref="Lines"/>).
/// </summary>
public sealed class ZiplineLauncherCatalog : IPlacedDevices<ZiplineLauncherState>
{
    private readonly ReplicationContext _replication;
    private readonly ImmutableArray<ActivatableZiplinePlacement> _launchers;
    private readonly ObjectExports _exports;
    private readonly ulong[] _actors;
    private readonly ulong[] _interactions;
    private readonly Dictionary<ulong, int> _byInteraction;

    private ZiplineLauncherCatalog(ReplicationContext replication, MapPaths paths, ImmutableArray<ActivatableZiplinePlacement> launchers)
    {
        _replication = replication;
        _launchers = launchers;
        _actors = [.. launchers.Select(launcher => paths.MapObject(paths.Level(launcher.Cell), launcher.Actor))];
        _interactions = [.. _actors.Select(actor => paths.MapObject(actor, ZiplineClasses.ActivationInteraction))];
        _byInteraction = _interactions.Index().ToDictionary(entry => entry.Item, entry => entry.Index);
        Lines = new LaunchedZiplines(replication, paths, launchers, _actors);
        _exports = paths.Exports();
    }

    /// <summary>The launchers of a map.</summary>
    /// <param name="replication">Replication context (knows the interaction enum).</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="map">The map's data.</param>
    /// <returns>The launchers, or null on a map without any.</returns>
    public static ZiplineLauncherCatalog? Of(ReplicationContext replication, MapPaths paths, MapData map)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(map);
        return map.ZiplineLaunchers.IsEmpty ? null : new ZiplineLauncherCatalog(replication, paths, map.ZiplineLaunchers);
    }

    /// <summary>The lines they shoot out, with the launchers' indexes.</summary>
    public LaunchedZiplines Lines { get; }

    /// <summary>Level that places a launcher.</summary>
    /// <param name="launcher">Launcher index.</param>
    /// <returns>The level.</returns>
    public string Cell(int launcher) => _launchers[launcher].Cell;

    /// <summary>Id of a launcher's interaction.</summary>
    /// <param name="launcher">Launcher index.</param>
    /// <returns>The id.</returns>
    public ulong Interaction(int launcher) => _interactions[launcher];

    /// <summary>The launcher an interaction id belongs to.</summary>
    /// <param name="interaction">Interaction id.</param>
    /// <returns>The launcher, or null when it is none of a launcher.</returns>
    public int? Find(ulong interaction) => _byInteraction.TryGetValue(interaction, out int launcher) ? launcher : null;

    /// <inheritdoc />
    /// <remarks>Also names what the launcher's line is spawned from and where it ends, so that the line can follow at once.</remarks>
    public IReadOnlyList<ChannelBunch> ExportBunches(int device) => [Bunches.Exports(_exports, [_interactions[device], .. Lines.Needs(device)])];

    /// <inheritdoc />
    public ChannelBunch OpenBunch(int device, int channel, int sequence, ZiplineLauncherState state)
    {
        Dictionary<string, object?> values = Values(device, state);
        values[PropertyNames.Role] = (ulong)NetRole.Authority;
        values[PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy;
        return new StaticActorInitialization(new StaticActorReference(_actors[device]), [_replication.Encode(ZiplineClasses.LauncherClass, values)])
        {
            Components = [InteractionContent(device, state)],
        }.ToBunch(channel, sequence);
    }

    /// <inheritdoc />
    public ChannelBunch UpdateBunch(int device, int channel, ZiplineLauncherState previous, ZiplineLauncherState state) => Bunches.Actor(channel, writer =>
    {
        if (previous.Deployed != state.Deployed)
        {
            _replication.Encode(ZiplineClasses.LauncherClass, Values(device, state)).Write(writer);
        }

        if (previous.Interaction != state.Interaction || previous.Hold != state.Hold)
        {
            InteractionContent(device, state).Write(writer);
        }
    });

    // The anchor at the far end shows with the line, or from the start where the map says so.
    private Dictionary<string, object?> Values(int device, ZiplineLauncherState state) => new()
    {
        [PropertyNames.HasSpawnedCable] = state.Deployed,
        [PropertyNames.HasBeenDeployed] = state.Deployed,
        [PropertyNames.ShowSecondAnchor] = state.Deployed || _launchers[device].TwoSideActivation,
    };

    // The state of the interaction, and the start of a hold while it runs.
    private StaticSubobjectContent InteractionContent(int device, ZiplineLauncherState state)
    {
        Dictionary<string, object?> values = new() { [PropertyNames.CurrentInteractionState] = (ulong)state.Interaction };
        if (state.Hold is { } hold)
        {
            values[PropertyNames.InteractionServerHoldStartedTime] = _launchers[device].Activation.HoldStartsAt(hold.PressedAt);
        }

        return new StaticSubobjectContent(_interactions[device], _replication.Encode(ClassPaths.StandardInteractionComponent, values));
    }
}
