using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The clouds of gas as one player sees them (<see cref="RaidWorld.Gas"/>): each within the distance mines are shown from
/// opens on a channel of its own, also for a player who comes while it is there, and the channel closes when the cloud is gone.
/// </summary>
internal sealed class PlayerGasClouds : IPlayerFamily
{
    private readonly ChannelRange _channels;

    private ActorChannelPool<CloudLink> _links;
    private Dictionary<GasCloudDefinition, ReliableKey> _exports = [];
    private HashSet<int> _failed = [];

    /// <summary>Creates the clouds of a connection that has none yet.</summary>
    /// <param name="channels">The channels the clouds share.</param>
    public PlayerGasClouds(ChannelRange channels)
    {
        _channels = channels;
        _links = new ActorChannelPool<CloudLink>(channels);
    }

    /// <summary>Cloud channels open now (or on the way).</summary>
    public int ChannelsInUse => _links.Count;

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerGasClouds copy = (PlayerGasClouds)MemberwiseClone();
        copy._links = _links.Copy();
        copy._exports = new Dictionary<GasCloudDefinition, ReliableKey>(_exports);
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

        foreach ((int cloud, CloudLink link) in _links)
        {
            if (link.Channel == channel)
            {
                _failed.Add(cloud);
            }
        }

        return true;
    }

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        IReadOnlyList<RaidGasCloud> clouds = player.Raid.Gas.Live;
        if (clouds.Count == 0 && _links.Count == 0)
        {
            return;
        }

        CloudSteps steps = new(this, player);
        _links.Advance(sender, steps);
        bool added = false;
        foreach (RaidGasCloud cloud in clouds)
        {
            if (_links.Contains(cloud.Number) || _failed.Contains(cloud.Number)
                || ArcRoutes.Distance(cloud.Location, player.RelevancePosition) > player.Raid.GameData.Mines.CullDistance)
            {
                continue;
            }

            if (_links.FreeChannel() is not { } channel)
            {
                break;
            }

            if (!_exports.TryGetValue(cloud.Kind, out ReliableKey export))
            {
                _exports[cloud.Kind] = export = sender.Queue(GasCloudBunches.ExportBunch(cloud.Kind));
            }

            _links.Set(cloud.Number, new CloudLink(ActorChannelStage.Exporting, channel, export));
            added = true;
        }

        if (added)
        {
            _links.Advance(sender, steps);
        }
    }

    // A cloud's channel on this connection: its stage and the bunch it waits for.
    private readonly record struct CloudLink(ActorChannelStage Stage, int Channel, ReliableKey? Key) : IActorChannelLink;

    // What a cloud's channel sends: the actor, and nothing more until it closes.
    private readonly struct CloudSteps(PlayerGasClouds owner, IPlayerChannelsContext player) : IActorChannelSteps<CloudLink>
    {
        public bool Waits(ReliableSender sender, int index, CloudLink link) => link.Key is { } key && sender.Pending(key);

        // Gone before its channel opened: this client does not get it.
        public bool Abandons(int index, CloudLink link) => link.Stage == ActorChannelStage.Exporting && Shown(index) is null;

        public CloudLink Spawn(ReliableSender sender, int index, CloudLink link)
        {
            sender.Queue(GasCloudBunches.OpenBunch(player.Raid.State.Replication, Shown(index)!, link.Channel, sender.NextSequence(link.Channel)));
            return Opened(link);
        }

        public CloudLink Name(ReliableSender sender, int index, CloudLink link) => Opened(link);

        public CloudLink Fill(ReliableSender sender, int index, CloudLink link) => Opened(link);

        public CloudLink Update(ReliableSender sender, int index, CloudLink link, bool waiting) => Shown(index) is null
            ? link with { Stage = ActorChannelStage.Closing, Key = sender.Queue(Bunches.Close(link.Channel, Bunches.Destroyed)) }
            : link;

        public void Closed(int index, CloudLink link)
        {
        }

        private static CloudLink Opened(CloudLink link) => link with { Stage = ActorChannelStage.Open, Key = null };

        // The cloud while the client is to have it.
        private RaidGasCloud? Shown(int number) =>
            owner._failed.Contains(number) ? null : player.Raid.Gas.Live.FirstOrDefault(cloud => cloud.Number == number);
    }
}
