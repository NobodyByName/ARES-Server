using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The raid's distant ARC activity as one player sees it (<see cref="DistantLandings"/>): the map's actor, once the raid has
/// started and the client has loaded its cell, then a call for each landing that starts and each later flight of the lights. A
/// client that gets here late is not shown the landings already started, but the next one is the right one for it too.
/// </summary>
internal sealed class PlayerLandings : IPlayerFamily
{
    private Stage _stage;
    private ReliableKey? _key;
    private bool _failed;

    // How many of the raid's starts this client was sent or came too late for, and the landing its count stands at.
    private int _startsSeen;
    private int _count;

    // How many flights of the lights had started when it was last sent one.
    private int _flightsSeen;

    private enum Stage
    {
        Closed,
        Exporting,
        Open,
        Closing,
    }

    /// <summary>A copy for speculative packet processing; it holds values only.</summary>
    /// <returns>The copy.</returns>
    public PlayerLandings Copy() => (PlayerLandings)MemberwiseClone();

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel)
    {
        if (channel != ChannelLayout.DistantLandings)
        {
            return false;
        }

        _failed = true;
        return true;
    }

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now) => false;

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        DistantLandings landings = player.Raid.Landings;
        if (player.Raid.LandingCatalog is not { } catalog || landings.BeganAt is null)
        {
            return;
        }

        bool wanted = !_failed && player.LevelVisible(catalog.Placement.Cell);
        bool delivered = _key is not { } key || !sender.Pending(key);
        switch (_stage)
        {
            case Stage.Closed when wanted:
                (_stage, _key) = (Stage.Exporting, sender.Queue(catalog.ExportBunch()));
                break;
            case Stage.Exporting when delivered:
                (_stage, _key) = (Stage.Open, sender.Queue(catalog.OpenBunch(landings, sender.NextSequence(ChannelLayout.DistantLandings))));
                _startsSeen = landings.Starts.Count;
                _count = landings.Starts.Count == 0 ? -1 : landings.Starts[^1];
                _flightsSeen = landings.FlightsStarted;
                break;
            case Stage.Open when !wanted && delivered:
                (_stage, _key) = (Stage.Closing, sender.Queue(Bunches.Close(ChannelLayout.DistantLandings, Bunches.LevelUnloaded)));
                break;
            case Stage.Open when landings.Starts.Count > _startsSeen:
                Start(catalog, sender, landings.Starts[^1]);
                _startsSeen = landings.Starts.Count;
                break;
            case Stage.Open when landings.FlightsStarted > _flightsSeen:
                _key = sender.Queue(catalog.LightsBunch(landings));
                _flightsSeen = landings.FlightsStarted;
                break;
            case Stage.Closing when delivered:
                (_stage, _key) = (Stage.Closed, null);
                break;
        }
    }

    private void Start(DistantLandingCatalog catalog, ReliableSender sender, int landing)
    {
        if (_count != landing - 1)
        {
            sender.Queue(catalog.BeforeBunch(landing));
        }

        _key = sender.Queue(catalog.StartBunch());
        _count = landing;
    }
}
