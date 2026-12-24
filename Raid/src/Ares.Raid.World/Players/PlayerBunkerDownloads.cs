using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The consoles of the Hidden Bunker as one player sees them while the client has their level, the player's holds on them,
/// and which of them the player's squad cannot use again.
/// </summary>
internal sealed class PlayerBunkerDownloads : ITimedFamily
{
    private readonly ChannelRange _channels;
    private Dictionary<int, (ConsoleChannel State, ReliableKey[] Keys, BunkerConsole? Shown)> _consoles = [];
    private HashSet<int> _failed = [];
    private (int Console, BunkerDownloadRole Role, uint Frame)? _hold;
    private int _barred;

    /// <summary>Creates the consoles of a connection that has none of them yet.</summary>
    /// <param name="channels">The channels of the consoles; none in a raid without a bunker.</param>
    public PlayerBunkerDownloads(ChannelRange channels) => _channels = channels;

    private enum ConsoleChannel
    {
        Closed,
        Exporting,
        Open,
        Closing,
    }

    /// <summary>Consoles whose state this client has.</summary>
    public int Ready => _consoles.Values.Count(console => console.State == ConsoleChannel.Open);

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerBunkerDownloads copy = (PlayerBunkerDownloads)MemberwiseClone();
        copy._consoles = new Dictionary<int, (ConsoleChannel, ReliableKey[], BunkerConsole?)>(_consoles);
        copy._failed = [.. _failed];
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel)
    {
        if (_channels.IndexOf(channel) is not { } index)
        {
            return false;
        }

        _failed.Add(index);
        return true;
    }

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        RaidWorld raid = player.Raid;
        if (raid.Downloads is not { } downloads || raid.DownloadCatalog?.Find(request.Target) is not { } found)
        {
            return false;
        }

        if (repeated || (request.Request & PendulumInput.PressRequest) == 0 || !Usable(player, request.Target)
            || !downloads.Hold(found.Console, found.Role, new BunkerDownloadHold(player.Member.Id, player.Member.Party[0], raid.WorldSeconds(now))))
        {
            return true;
        }

        _hold = (found.Console, found.Role, request.Frame);
        PlayerBunkerInteractions.Begin(player, request, downloads.Interaction(found.Role), now);
        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        player.Phase == DeliveryPhase.Possessed && _hold is null && player.Raid is { Downloads: { } downloads, DownloadCatalog: { } catalog }
        && catalog.Find(target) is { } found && !_failed.Contains(found.Console) && _consoles.GetValueOrDefault(found.Console).State == ConsoleChannel.Open
        && downloads.Usable(found.Console, found.Role, player.Member.Party[0]);

    /// <inheritdoc />
    public PromptReach? ReachOf(IPlayerChannelsContext player, ulong target) =>
        player.Raid is { Downloads: { } downloads, DownloadCatalog: { } catalog } && catalog.Find(target) is { } found
            ? PromptReach.Of(downloads.Point(found.Console).InteractionLocation, InteractionMovementParameters.StationaryPromptDistance)
            : null;

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) => player.Raid is { Downloads: not null, DownloadCatalog: { } catalog } && catalog.Find(target) is not null;

    /// <inheritdoc />
    public bool UsableWhileDowned(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool HoldsFrames(IPlayerChannelsContext player) => _hold is not null;

    /// <inheritdoc />
    /// <remarks>Also ends the player's hold once it succeeded. An interaction without a hold runs to its end, whether they move or not.</remarks>
    public void FollowInput(IPlayerChannelsContext player, double now)
    {
        if (_hold is not { } hold || player.Raid.Downloads is not { } downloads)
        {
            return;
        }

        BunkerInteraction interaction = downloads.Interaction(hold.Role);
        if (downloads.Consoles[hold.Console].Hold?.Player != player.Member.Id)
        {
            _hold = null;
            Reward(player, hold.Console, hold.Role);
            PlayerBunkerInteractions.Succeed(player, interaction, now);
        }
        else if (interaction.HoldSeconds > 0 && player.MovedSince(hold.Frame))
        {
            LetGo(player);
        }
        else
        {
            _hold = hold with { Frame = Math.Max(hold.Frame, player.InputFrame ?? hold.Frame) };
        }
    }

    /// <inheritdoc />
    public InterruptionOutcome Interrupt(IPlayerChannelsContext player, ReliableSender sender, Interruption cause, double now) => LetGo(player);

    // The player lets go of the console. It is usable again, unless the interaction had just succeeded: then it ends as such.
    private InterruptionOutcome LetGo(IPlayerChannelsContext player)
    {
        if (_hold is not { } hold)
        {
            return InterruptionOutcome.Nothing;
        }

        _hold = null;
        bool stopped = player.Raid.Downloads?.Release(player.Member.Id) == true;
        if (!stopped)
        {
            Reward(player, hold.Console, hold.Role);
        }

        player.ShownInteractionEvent(stopped ? LastInteractionEvent.Failed : LastInteractionEvent.Succeeded);
        return stopped ? InterruptionOutcome.Failed : InterruptionOutcome.Nothing;
    }

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        if (player.Raid is not { Downloads: { } downloads, DownloadCatalog: { } catalog })
        {
            return;
        }

        for (int index = 0; index < downloads.Consoles.Count; index++)
        {
            ServiceConsole(sender, catalog, index, downloads.Consoles[index], player.LevelVisible(catalog.Cell(index)));
        }

        Bar(player, sender, downloads, catalog);
    }

    // Retrieving data gives experience, once per console and player.
    private static void Reward(IPlayerChannelsContext player, int console, BunkerDownloadRole role)
    {
        if (role == BunkerDownloadRole.Retrieve && player.Raid.DownloadCatalog is { } catalog)
        {
            player.Raid.Experience.Interacted(player.Member, catalog.Interaction(console, role), [GameNames.Interactions.RetrieveBunkerData], first: true);
        }
    }

    // Gives the client a console while it has the console's level.
    private void ServiceConsole(ReliableSender sender, BunkerDownloadCatalog catalog, int index, BunkerConsole console, bool present)
    {
        (ConsoleChannel state, ReliableKey[] keys, BunkerConsole? shown) = _consoles.GetValueOrDefault(index, (ConsoleChannel.Closed, [], null));
        if (_failed.Contains(index) || Array.Exists(keys, sender.Pending))
        {
            return;
        }

        int channel = _channels.Channel(index);
        switch (state)
        {
            case ConsoleChannel.Closed when present:
                (state, keys) = (ConsoleChannel.Exporting, [sender.Queue(catalog.ExportBunch(index))]);
                break;
            case ConsoleChannel.Exporting when !present:
            case ConsoleChannel.Closing:
                (state, keys, shown) = (ConsoleChannel.Closed, [], null);
                break;
            case ConsoleChannel.Exporting:
                (state, keys, shown) = (ConsoleChannel.Open, [sender.Queue(catalog.OpenBunch(index, channel, sender.NextSequence(channel), console))], console);
                break;
            case ConsoleChannel.Open when !present:
                (state, keys) = (ConsoleChannel.Closing, [sender.Queue(Bunches.Close(channel, Bunches.LevelUnloaded))]);
                break;
            case ConsoleChannel.Open when !ReferenceEquals(console, shown):
                (keys, shown) = (catalog.UpdateBunch(index, channel, shown!, console) is { } update ? [sender.Queue(update)] : [], console);
                break;
            default:
                return;
        }

        _consoles[index] = (state, keys, shown);
    }

    // Tells the client which consoles it has and may not use again, whenever there are others than before.
    private void Bar(IPlayerChannelsContext player, ReliableSender sender, BunkerDownloadStates downloads, BunkerDownloadCatalog catalog)
    {
        if (player.Phase != DeliveryPhase.Possessed || downloads.Retrieved.Count == 0)
        {
            return;
        }

        int barred = 0;
        foreach ((int console, long squad) in downloads.Retrieved)
        {
            if (squad == player.Member.Party[0] && _consoles.GetValueOrDefault(console).State == ConsoleChannel.Open)
            {
                barred |= 1 << console;
            }
        }

        if (barred == _barred)
        {
            return;
        }

        _barred = barred;
        ulong[] interactions =
        [
            .. from console in Enumerable.Range(0, downloads.Consoles.Count)
               where (barred & (1 << console)) != 0
               from role in Enum.GetValues<BunkerDownloadRole>()
               select catalog.Interaction(console, role),
        ];
        player.ShowAccess(sender, player.Access with { Barred = interactions });
    }
}
