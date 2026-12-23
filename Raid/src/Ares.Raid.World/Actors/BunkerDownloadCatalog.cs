using Ares.Common.GameData;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The consoles of the map's Hidden Bunker as clients get them. The map places them: a console and its two interactions are
/// named by their map paths, and its channel opens with their state.
/// </summary>
public sealed class BunkerDownloadCatalog
{
    private static readonly BunkerDownloadRole[] s_roles = Enum.GetValues<BunkerDownloadRole>();

    private readonly ReplicationContext _replication;
    private readonly BunkerDownloads _downloads;
    private readonly ObjectExports _placed;
    private readonly ulong[] _consoles;
    private readonly ulong[][] _interactions;
    private readonly Dictionary<ulong, (int Console, BunkerDownloadRole Role)> _roles = [];

    private BunkerDownloadCatalog(ReplicationContext replication, MapPaths paths, BunkerDownloads downloads)
    {
        _replication = replication;
        _downloads = downloads;
        _consoles = [.. downloads.Points.Select(point => paths.MapObject(paths.Level(point.Cell), point.Actor))];
        _interactions = [.. _consoles.Select(console => s_roles.Select(role => paths.MapObject(console, Component(role))).ToArray())];
        _placed = paths.Exports();
        for (int console = 0; console < _consoles.Length; console++)
        {
            foreach (BunkerDownloadRole role in s_roles)
            {
                _roles[Interaction(console, role)] = (console, role);
            }
        }
    }

    /// <summary>The consoles of a map.</summary>
    /// <param name="replication">Replication context (knows the interaction and console-state enums).</param>
    /// <param name="paths">Map path ids.</param>
    /// <param name="map">The map's data.</param>
    /// <returns>The consoles, or null on a map without a Hidden Bunker.</returns>
    public static BunkerDownloadCatalog? Of(ReplicationContext replication, MapPaths paths, MapData map)
    {
        ArgumentNullException.ThrowIfNull(replication);
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(map);
        return map.HiddenBunker is { } bunker ? new BunkerDownloadCatalog(replication, paths, bunker.Downloads) : null;
    }

    /// <summary>Level that places a console.</summary>
    /// <param name="console">Index of the console.</param>
    /// <returns>The level.</returns>
    public string Cell(int console) => _downloads.Points[console].Cell;

    /// <summary>Id of an interaction of a console.</summary>
    /// <param name="console">Index of the console.</param>
    /// <param name="role">What the interaction does.</param>
    /// <returns>The id.</returns>
    public ulong Interaction(int console, BunkerDownloadRole role) => _interactions[console][(int)role];

    /// <summary>What an interaction id names.</summary>
    /// <param name="interaction">Interaction id.</param>
    /// <returns>The console's index and what the interaction does, or null when it is none of a console.</returns>
    public (int Console, BunkerDownloadRole Role)? Find(ulong interaction) =>
        _roles.TryGetValue(interaction, out (int Console, BunkerDownloadRole Role) found) ? found : null;

    /// <summary>Exports a console's interactions, with the console and its level.</summary>
    /// <param name="console">Index of the console.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch ExportBunch(int console) => Bunches.Exports(_placed, _interactions[console]);

    /// <summary>Opens a console's channel with its state and that of its interactions.</summary>
    /// <param name="index">Index of the console.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="sequence">Reliable sequence number.</param>
    /// <param name="console">The console.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch OpenBunch(int index, int channel, int sequence, BunkerConsole console)
    {
        ArgumentNullException.ThrowIfNull(console);
        return new StaticActorInitialization(new StaticActorReference(_consoles[index]),
        [
            _replication.Encode(BunkerDownloadClasses.ConsoleClass, new Dictionary<string, object?>
            {
                [PropertyNames.Role] = (ulong)NetRole.Authority,
                [PropertyNames.RemoteRole] = (ulong)NetRole.SimulatedProxy,
                [PropertyNames.State] = (ulong)console.State,
            }),
        ])
        {
            Components = [.. s_roles.Select(role => Content(index, role, console))],
        }.ToBunch(channel, sequence);
    }

    /// <summary>Updates an open console channel with what changed.</summary>
    /// <param name="index">Index of the console.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="previous">The console as the client has it.</param>
    /// <param name="console">The console now.</param>
    /// <returns>The bunch, or null when nothing the client sees changed.</returns>
    public ChannelBunch? UpdateBunch(int index, int channel, BunkerConsole previous, BunkerConsole console)
    {
        ArgumentNullException.ThrowIfNull(previous);
        ArgumentNullException.ThrowIfNull(console);
        ActorContentBlock? actor = previous.State == console.State ? null
            : _replication.Encode(BunkerDownloadClasses.ConsoleClass, new Dictionary<string, object?> { [PropertyNames.State] = (ulong)console.State });
        StaticSubobjectContent[] components =
        [
            .. s_roles.Where(role => previous.Interaction(role) != console.Interaction(role)).Select(role => Content(index, role, console)),
        ];
        return actor is null && components.Length == 0 ? null : Bunches.Actor(channel, writer =>
        {
            actor?.Write(writer);
            Array.ForEach(components, component => component.Write(writer));
        });
    }

    private static string Component(BunkerDownloadRole role) =>
        role == BunkerDownloadRole.Start ? BunkerDownloadClasses.StartComponent : BunkerDownloadClasses.RetrieveComponent;

    // The state of an interaction, and the start of a hold while it runs.
    private StaticSubobjectContent Content(int index, BunkerDownloadRole role, BunkerConsole console)
    {
        CurrentInteractionState state = console.Interaction(role);
        BunkerInteraction shared = role == BunkerDownloadRole.Start ? _downloads.Start : _downloads.Retrieve;
        Dictionary<string, object?> values = new() { [PropertyNames.CurrentInteractionState] = (ulong)state };
        if (state == CurrentInteractionState.Ongoing && console.Hold is { } hold && shared.Type == StandardInteractionType.Hold)
        {
            values[PropertyNames.InteractionServerHoldStartedTime] = shared.HoldStartsAt(hold.PressedAt);
        }

        return new StaticSubobjectContent(Interaction(index, role), _replication.Encode(MultiProbeClasses.InteractionClass, values));
    }
}
