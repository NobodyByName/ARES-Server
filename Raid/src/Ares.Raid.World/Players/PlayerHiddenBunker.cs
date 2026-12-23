using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The Hidden Bunker as one player sees it: its antennas, wherever they stand (their map marker needs them), its relay once
/// the client has the relay's level, and the player's holds on the antennas. Its doors are doors like the others.
/// </summary>
internal sealed class PlayerHiddenBunker : IPlayerFamily
{
    private readonly ChannelRange _channels;
    private Dictionary<int, (AntennaChannel State, ReliableKey[] Keys, BunkerAntenna? Shown)> _antennas = [];
    private (AntennaChannel State, ReliableKey[] Keys, int Shown) _relay = (AntennaChannel.Closed, [], 0);
    private HashSet<int> _failed = [];
    private (int Antenna, BunkerAntennaRole Role, uint Frame)? _hold;

    /// <summary>Creates the bunker of a connection that has none of it yet.</summary>
    /// <param name="channels">The channels of the antennas, then that of the relay; none in a raid without a bunker.</param>
    public PlayerHiddenBunker(ChannelRange channels) => _channels = channels;

    private enum AntennaChannel
    {
        Closed,
        Exporting,
        Spawning,
        NamingComponents,
        SettingInteractions,
        Open,
        Closing,
    }

    /// <summary>Antennas whose state this client has.</summary>
    public int Ready => _antennas.Values.Count(antenna => antenna.State == AntennaChannel.Open);

    /// <summary>Antenna interactions this player held to the end.</summary>
    public int Completed { get; private set; }

    /// <summary>Antenna interactions this player stopped holding.</summary>
    public int Cancelled { get; private set; }

    /// <summary>Whether this player holds an interaction of an antenna.</summary>
    public bool Holding => _hold is not null;

    /// <summary>A copy for speculative packet processing.</summary>
    /// <returns>The copy.</returns>
    public PlayerHiddenBunker Copy()
    {
        PlayerHiddenBunker copy = (PlayerHiddenBunker)MemberwiseClone();
        copy._antennas = new Dictionary<int, (AntennaChannel, ReliableKey[], BunkerAntenna?)>(_antennas);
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
        if (HiddenBunkerCatalog.Find(request.Target, raid.Bunker) is not { } found)
        {
            return false;
        }

        double at = raid.WorldSeconds(now);
        if (repeated || (request.Request & PendulumInput.PressRequest) == 0 || !Usable(player, request.Target)
            || !raid.Bunker!.Hold(found.Antenna, found.Role, player.Member.Id, at))
        {
            return true;
        }

        _hold = (found.Antenna, found.Role, request.Frame);
        player.Member.Weapons.InteractionBlocksReload(request.Frame);
        BunkerInteraction interaction = raid.Bunker.Interaction(found.Role);
        bool press = interaction.Type == StandardInteractionType.Press;
        player.ShowInteraction(new PawnInteraction(request.Target, LastInteractionEvent.AlignmentStarted, at, at, interaction.HoldStartsAt(at), 0, Immobilizes: true),
            press ? interaction.EndsAt(at) : null,
            InteractNodeSource.Of(raid.GameData.Data, interaction.AnimationContainer, null, 0, interaction.AlignmentSeconds, press ? 0 : interaction.HoldSeconds, restages: false));
        if (press)
        {
            player.ExtendFrameHold(now + interaction.EndsAt(0) + PlayerChannels.BreachEndingSeconds);
        }

        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        player.Phase == DeliveryPhase.Possessed && _hold is null && HiddenBunkerCatalog.Find(target, player.Raid.Bunker) is { } found
        && !_failed.Contains(found.Antenna) && _antennas.GetValueOrDefault(found.Antenna).State == AntennaChannel.Open
        && player.Raid.Bunker!.Antennas[found.Antenna].Interaction(found.Role) == CurrentInteractionState.Idle;

    /// <summary>
    /// Ends the player's hold once it succeeded, or when the player moves: like a breach, the client stops it on its side
    /// and sends no request. A press runs to its end.
    /// </summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="now">Raid clock.</param>
    public void CancelHoldOnMovement(IPlayerChannelsContext player, double now)
    {
        if (_hold is not { } hold || player.Raid.Bunker is not { } bunker)
        {
            return;
        }

        bool press = bunker.Interaction(hold.Role).Type == StandardInteractionType.Press;
        if (bunker.Antennas[hold.Antenna].Hold?.Player != player.Member.Id)
        {
            _hold = null;
            Completed++;
            if (press)
            {
                return;
            }

            player.HoldFrames(now + PlayerChannels.BreachEndingSeconds);
            player.ShownInteractionEvent(LastInteractionEvent.Succeeded);
        }
        else if (!press && player.MovedSince(hold.Frame))
        {
            Interrupt(player);
        }
        else
        {
            _hold = hold with { Frame = Math.Max(hold.Frame, player.InputFrame ?? hold.Frame) };
        }
    }

    /// <summary>The player lets go of the antenna: they moved, went down, were stunned or left. It is usable again.</summary>
    /// <param name="player">The player's channels.</param>
    /// <returns>Whether they held one.</returns>
    public bool Interrupt(IPlayerChannelsContext player)
    {
        if (_hold is null)
        {
            return false;
        }

        _hold = null;
        if (player.Raid.Bunker?.Release(player.Member.Id) != true)
        {
            return false;
        }

        Cancelled++;
        player.ShownInteractionEvent(LastInteractionEvent.Failed);
        return true;
    }

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        if (player.Raid is not { Bunker: { } bunker, BunkerCatalog: { } catalog })
        {
            return;
        }

        for (int index = 0; index < bunker.Antennas.Count; index++)
        {
            ServiceAntenna(sender, catalog, index, bunker.Antennas[index]);
        }

        ServiceRelay(sender, catalog, bunker.Antennas.Count, player.LevelVisible(catalog.RelayCell), bunker.Activations);
    }

    // Gives the client an antenna: exports what it names, spawns it, names its interactions, then sends their state. The
    // channel gets every later change.
    private void ServiceAntenna(ReliableSender sender, HiddenBunkerCatalog catalog, int index, BunkerAntenna antenna)
    {
        (AntennaChannel state, ReliableKey[] keys, BunkerAntenna? shown) = _antennas.GetValueOrDefault(index, (AntennaChannel.Closed, [], null));
        if (_failed.Contains(index) || Array.Exists(keys, sender.Pending))
        {
            return;
        }

        int channel = _channels.Channel(index);
        switch (state)
        {
            case AntennaChannel.Closed:
                (state, keys) = (AntennaChannel.Exporting, [.. catalog.ExportBunches(antenna.Spot.Direction).Select(sender.Queue)]);
                break;
            case AntennaChannel.Exporting:
                (state, keys, shown) = (AntennaChannel.Spawning, [sender.Queue(catalog.OpenBunch(index, antenna, channel, sender.NextSequence(channel)))], antenna);
                break;
            case AntennaChannel.Spawning:
                (state, keys) = (AntennaChannel.NamingComponents, [sender.Queue(HiddenBunkerCatalog.ComponentExportBunch(index))]);
                break;
            case AntennaChannel.NamingComponents:
                // The interactions of the state the antenna was spawned with; a later one follows as an update.
                (state, keys) = (AntennaChannel.SettingInteractions, [sender.Queue(catalog.InteractionBunch(index, shown!, channel))]);
                break;
            case AntennaChannel.SettingInteractions:
                (state, keys) = (AntennaChannel.Open, []);
                break;
            case AntennaChannel.Open when !ReferenceEquals(antenna, shown):
                (keys, shown) = (catalog.UpdateBunch(index, channel, shown!, antenna) is { } update ? [sender.Queue(update)] : [], antenna);
                break;
            default:
                return;
        }

        _antennas[index] = (state, keys, shown);
    }

    // Gives the client the relay while it has the relay's level.
    private void ServiceRelay(ReliableSender sender, HiddenBunkerCatalog catalog, int index, bool present, int activations)
    {
        (AntennaChannel state, ReliableKey[] keys, int shown) = _relay;
        if (_failed.Contains(index) || Array.Exists(keys, sender.Pending))
        {
            return;
        }

        int channel = _channels.Channel(index);
        switch (state)
        {
            case AntennaChannel.Closed when present:
                (state, keys) = (AntennaChannel.Exporting, [sender.Queue(catalog.RelayExportBunch())]);
                break;
            case AntennaChannel.Exporting when !present:
            case AntennaChannel.Closing:
                (state, keys) = (AntennaChannel.Closed, []);
                break;
            case AntennaChannel.Exporting:
                (state, keys, shown) = (AntennaChannel.Open, [sender.Queue(catalog.RelayOpenBunch(channel, sender.NextSequence(channel), activations))], activations);
                break;
            case AntennaChannel.Open when !present:
                (state, keys) = (AntennaChannel.Closing, [sender.Queue(Bunches.Close(channel, Bunches.LevelUnloaded))]);
                break;
            case AntennaChannel.Open when shown != activations:
                (keys, shown) = ([sender.Queue(catalog.RelayUpdateBunch(channel, activations))], activations);
                break;
            default:
                return;
        }

        _relay = (state, keys, shown);
    }
}
