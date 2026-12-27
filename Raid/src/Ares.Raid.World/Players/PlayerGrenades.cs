using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The standard timed grenades raiders throw as one player sees them, each on a channel of its own while live
/// and briefly after detonation so clients receive the real <c>AGrenadeWorldItem</c> spawn and explosion RPC.
/// </summary>
internal sealed class PlayerGrenades : IPlayerFamily
{
    private const double RelevanceRadius = 15000;

    private readonly ChannelRange _channels;
    private ActorChannelPool<GrenadeLink> _links;
    private Dictionary<ulong, ReliableKey> _exports = [];
    private HashSet<int> _failed = [];

    /// <summary>Creates the grenade tracker for a connection that has seen none yet.</summary>
    /// <param name="channels">The channels grenades share.</param>
    public PlayerGrenades(ChannelRange channels)
    {
        _channels = channels;
        _links = new ActorChannelPool<GrenadeLink>(channels);
    }

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerGrenades copy = (PlayerGrenades)MemberwiseClone();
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

        foreach ((int grenade, GrenadeLink link) in _links)
        {
            if (link.Channel == channel)
            {
                _failed.Add(grenade);
            }
        }

        return true;
    }

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        RaidWorld raid = player.Raid;
        if (raid.Grenades.All.Count == 0)
        {
            return;
        }

        GrenadeSteps steps = new(this, player);
        _links.Advance(sender, steps);
        foreach (RaidGrenade grenade in raid.Grenades.All)
        {
            if (grenade.Detonated || _links.Contains(grenade.Index) || _failed.Contains(grenade.Index) || !Relevant(player, grenade))
            {
                continue;
            }

            if (_links.FreeChannel() is not { } channel)
            {
                break;
            }

            ulong archetype = raid.GrenadeBunches.Archetype(grenade);
            if (!_exports.ContainsKey(archetype))
            {
                _exports[archetype] = sender.Queue(raid.GrenadeBunches.ExportBunch(archetype));
            }

            _links.Set(grenade.Index, new GrenadeLink(ActorChannelStage.Exporting, channel, null));
        }

        _links.Advance(sender, steps);
    }

    private static bool Relevant(IPlayerChannelsContext player, RaidGrenade grenade) =>
        ArcRoutes.Distance(grenade.Location, player.RelevancePosition) <= RelevanceRadius;

    private readonly record struct GrenadeLink(ActorChannelStage Stage, int Channel, ReliableKey? Key) : IActorChannelLink;

    private readonly struct GrenadeSteps(PlayerGrenades grenades, IPlayerChannelsContext player) : IActorChannelSteps<GrenadeLink>
    {
        private GrenadeBunches Bunch => player.Raid.GrenadeBunches;

        public bool Waits(ReliableSender sender, int index, GrenadeLink link) => link.Stage == ActorChannelStage.Exporting
            ? sender.Pending(grenades._exports[Bunch.Archetype(Grenade(index))])
            : link.Key is { } key && sender.Pending(key);

        public bool Abandons(int index, GrenadeLink link) => link.Stage == ActorChannelStage.Exporting && Grenade(index).Detonated;

        public GrenadeLink Spawn(ReliableSender sender, int index, GrenadeLink link)
        {
            RaidGrenade grenade = Grenade(index);
            bool named = player.Mapped(grenade.Owner.Pawn);
            return link with
            {
                Stage = ActorChannelStage.Spawning,
                Key = sender.Queue(Bunch.OpenBunch(grenade, link.Channel, sender.NextSequence(link.Channel), named)),
            };
        }

        public GrenadeLink Name(ReliableSender sender, int index, GrenadeLink link) =>
            link with { Stage = ActorChannelStage.Open };

        public GrenadeLink Fill(ReliableSender sender, int index, GrenadeLink link) =>
            link with { Stage = ActorChannelStage.Open };

        public GrenadeLink Update(ReliableSender sender, int index, GrenadeLink link, bool waiting)
        {
            RaidGrenade grenade = Grenade(index);
            if (!grenade.Detonated)
            {
                return link;
            }

            sender.Queue(Bunch.ExplodeBunch(link.Channel));
            return link with { Stage = ActorChannelStage.Closing, Key = sender.Queue(Bunches.Close(link.Channel, Bunches.Destroyed)) };
        }

        public void Closed(int index, GrenadeLink link)
        {
        }

        private RaidGrenade Grenade(int index) => player.Raid.Grenades.All[index];
    }
}
