using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The ARCs that drop in as one player sees them (<see cref="WorldArcs.Arrivals"/>): each trail within the distance its ARC
/// is shown from opens on a channel of its own and starts at once, with the seconds left until it hits. The channel closes
/// when the trail is over. A trail that has already hit does not open any more.
/// </summary>
internal sealed class PlayerArrivals : IPlayerFamily
{
    private readonly ChannelRange _channels;

    private ActorChannelPool<ArrivalLink> _links;
    private Dictionary<ulong, ReliableKey> _exports = [];
    private HashSet<int> _failed = [];

    /// <summary>Creates the arrivals of a connection that has none yet.</summary>
    /// <param name="channels">The channels the trails share.</param>
    public PlayerArrivals(ChannelRange channels)
    {
        _channels = channels;
        _links = new ActorChannelPool<ArrivalLink>(channels);
    }

    /// <summary>Trail channels open now (or on the way).</summary>
    public int ChannelsInUse => _links.Count;

    /// <summary>A copy for speculative packet processing.</summary>
    /// <returns>The copy.</returns>
    public PlayerArrivals Copy()
    {
        PlayerArrivals copy = (PlayerArrivals)MemberwiseClone();
        copy._links = _links.Copy();
        copy._exports = new Dictionary<ulong, ReliableKey>(_exports);
        copy._failed = [.. _failed];
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel)
    {
        if (!_channels.Contains(channel))
        {
            return false;
        }

        foreach ((int arrival, ArrivalLink link) in _links)
        {
            if (link.Channel == channel)
            {
                _failed.Add(arrival);
            }
        }

        return true;
    }

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now) => false;

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        IReadOnlyList<WorldArrival> arrivals = player.Raid.Arcs.Arrivals;
        if (arrivals.Count == 0 && _links.Count == 0)
        {
            return;
        }

        ArrivalSteps steps = new(this, player, now);
        _links.Advance(sender, steps);
        bool added = false;
        foreach (WorldArrival arrival in arrivals)
        {
            if (arrival.LandsAt <= now || _links.Contains(arrival.Number) || _failed.Contains(arrival.Number)
                || ArcRoutes.Distance(arrival.Location, player.RelevancePosition) > arrival.Class.NetCullDistance)
            {
                continue;
            }

            if (_links.FreeChannel() is not { } channel)
            {
                break;
            }

            ulong archetype = ArcArrivalBunches.Archetype(arrival.Class);
            if (!_exports.TryGetValue(archetype, out ReliableKey export))
            {
                export = sender.Queue(ArcArrivalBunches.ExportBunch(archetype));
                _exports[archetype] = export;
            }

            _links.Set(arrival.Number, new ArrivalLink(ActorChannelStage.Exporting, channel, export));
            added = true;
        }

        if (added)
        {
            _links.Advance(sender, steps);
        }
    }

    // A trail's channel on this connection: its stage and the bunch it waits for.
    private readonly record struct ArrivalLink(ActorChannelStage Stage, int Channel, ReliableKey? Key) : IActorChannelLink;

    // What a trail's channel sends: its component is named, the actor spawned and its fall started together; then nothing
    // until it closes.
    private readonly struct ArrivalSteps(PlayerArrivals owner, IPlayerChannelsContext player, double now) : IActorChannelSteps<ArrivalLink>
    {
        public bool Waits(ReliableSender sender, int index, ArrivalLink link) => link.Key is { } key && sender.Pending(key);

        // It hit before its channel opened: this client does not get it.
        public bool Abandons(int index, ArrivalLink link) =>
            link.Stage == ActorChannelStage.Exporting && !(Arrival(index)?.LandsAt > now && !owner._failed.Contains(index));

        public ArrivalLink Spawn(ReliableSender sender, int index, ArrivalLink link)
        {
            WorldArrival arrival = Arrival(index)!;
            sender.Queue(ArcArrivalBunches.ComponentExportBunch(arrival));
            sender.Queue(ArcArrivalBunches.OpenBunch(player.Raid.State.Replication, arrival, link.Channel, sender.NextSequence(link.Channel)));
            return link with { Stage = ActorChannelStage.Spawning, Key = sender.Queue(ArcArrivalBunches.StartBunch(link.Channel, arrival.LandsAt - now)) };
        }

        // Its component and its start came with the spawn: the channel is open once the client has those.
        public ArrivalLink Name(ReliableSender sender, int index, ArrivalLink link) => link with { Stage = ActorChannelStage.Open, Key = null };

        public ArrivalLink Fill(ReliableSender sender, int index, ArrivalLink link) => link with { Stage = ActorChannelStage.Open, Key = null };

        public ArrivalLink Update(ReliableSender sender, int index, ArrivalLink link, bool waiting) =>
            Arrival(index) is null
                ? link with { Stage = ActorChannelStage.Closing, Key = sender.Queue(Bunches.Close(link.Channel, Bunches.Destroyed)) }
                : link;

        public void Closed(int index, ArrivalLink link)
        {
        }

        private WorldArrival? Arrival(int number) => player.Raid.Arcs.Arrivals.FirstOrDefault(arrival => arrival.Number == number);
    }
}
