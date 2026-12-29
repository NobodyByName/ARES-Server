using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The map's rideable ziplines as one player sees them: the lines of the cells the client reports visible, each with its
/// attach interaction idle, and the player's attach presses. The client rides a line it presses on its own.
/// </summary>
internal sealed class PlayerZiplines : IUsableFamily
{
    private const int MaxLinesInFlight = 8;

    private readonly ChannelRange _channels;
    private Dictionary<int, (LineChannel State, ReliableKey[] Keys)> _lines = [];
    private HashSet<int> _failed = [];

    /// <summary>Creates the ziplines of a connection that has none yet.</summary>
    /// <param name="channels">The lines' channels, one each.</param>
    public PlayerZiplines(ChannelRange channels) => _channels = channels;

    private enum LineChannel
    {
        Closed,
        Exporting,
        Opening,
        Open,
        Closing,
    }

    /// <summary>Lines whose attach interaction this client has.</summary>
    public int Ready => _lines.Values.Count(line => line.State == LineChannel.Open);

    /// <summary>Attach presses on lines this client has.</summary>
    public int Attaches { get; private set; }

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerZiplines copy = (PlayerZiplines)MemberwiseClone();
        copy._lines = new Dictionary<int, (LineChannel, ReliableKey[])>(_lines);
        copy._failed = [.. _failed];
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel)
    {
        if (_channels.IndexOf(channel) is not { } line)
        {
            return false;
        }

        _failed.Add(line);
        return true;
    }

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        // A press attaches the client's character to the line; the client rides it from that frame on.
        if (player.Raid.Ziplines.ByInteraction(request.Target) is not { } line || _lines.GetValueOrDefault(line.Index).State != LineChannel.Open)
        {
            return false;
        }

        if ((request.Request & PendulumInput.PressRequest) == 0 || repeated)
        {
            return true;
        }

        Attaches++;
        RaidGameData data = player.Raid.GameData;
        player.RideZipline(request.Frame, ZiplineLine.From(data.Data, data.Map.ZiplineLines[line.Index]));
        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) => player.Raid.Ziplines.ByInteraction(target) is not null;

    /// <inheritdoc />
    public bool UsableWhileDowned(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        // Replicates the lines of the cells the client reports visible: exports each line's path, opens its channel
        // with the attach interaction idle, and closes the channel when the cell unloads.
        RaidWorld raid = player.Raid;
        Func<ReliableKey, bool> pending = sender.Pending;
        int inFlight = _lines.Values.Count(line => line.Keys.Any(pending));
        foreach (PlacedZipline line in raid.Ziplines.Lines)
        {
            (LineChannel state, ReliableKey[] keys) = _lines.GetValueOrDefault(line.Index, (LineChannel.Closed, []));
            if (keys.Any(pending))
            {
                continue;
            }

            int channel = _channels.Channel(line.Index);
            (LineChannel State, ReliableKey[] Keys) delivered = state switch
            {
                LineChannel.Exporting => (LineChannel.Opening, [sender.Queue(raid.Ziplines.OpenBunch(line, channel, sender.NextSequence(channel), CurrentInteractionState.Idle))]),
                LineChannel.Opening => (LineChannel.Open, []),
                LineChannel.Closing => (LineChannel.Closed, []),
                _ => (state, keys),
            };
            (state, keys) = delivered;

            bool wanted = player.LevelVisible(line.Cell) && !_failed.Contains(line.Index);
            switch (state)
            {
                case LineChannel.Closed when wanted && inFlight < MaxLinesInFlight:
                    (state, keys) = (LineChannel.Exporting, [sender.Queue(raid.Ziplines.ExportBunch(line))]);
                    inFlight++;
                    break;
                case LineChannel.Open when !wanted:
                    (state, keys) = (LineChannel.Closing, [sender.Queue(Bunches.Close(channel, Bunches.LevelUnloaded))]);
                    break;
            }

            // A line without an entry is closed with nothing pending, which keeps the table (copied with the connection
            // state) to the lines the client has or is getting.
            if (state == LineChannel.Closed && keys.Length == 0)
            {
                _lines.Remove(line.Index);
            }
            else
            {
                _lines[line.Index] = (state, keys);
            }
        }
    }
}
