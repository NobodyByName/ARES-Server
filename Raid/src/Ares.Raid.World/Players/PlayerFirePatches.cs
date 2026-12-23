using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The fire dead ARCs leave on the ground as one player sees it (<see cref="WorldArcs.FirePatches"/>): each patch within the
/// distance its ARC is shown from opens on a channel of its own, then tells of every flame it has, and of each new one as it
/// settles. The channel closes when the patch is out.
/// </summary>
internal sealed class PlayerFirePatches : IPlayerFamily
{
    private readonly ChannelRange _channels;

    private ActorChannelPool<PatchLink> _links;
    private ReliableKey? _export;
    private HashSet<int> _failed = [];

    /// <summary>Creates the patches of a connection that has none yet.</summary>
    /// <param name="channels">The channels the patches share.</param>
    public PlayerFirePatches(ChannelRange channels)
    {
        _channels = channels;
        _links = new ActorChannelPool<PatchLink>(channels);
    }

    /// <summary>Patch channels open now (or on the way).</summary>
    public int ChannelsInUse => _links.Count;

    /// <summary>A copy for speculative packet processing.</summary>
    /// <returns>The copy.</returns>
    public PlayerFirePatches Copy()
    {
        PlayerFirePatches copy = (PlayerFirePatches)MemberwiseClone();
        copy._links = _links.Copy();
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

        foreach ((int patch, PatchLink link) in _links)
        {
            if (link.Channel == channel)
            {
                _failed.Add(patch);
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
        IReadOnlyList<WorldFirePatch> patches = player.Raid.Arcs.FirePatches;
        if (patches.Count == 0 && _links.Count == 0)
        {
            return;
        }

        PatchSteps steps = new(this, player);
        _links.Advance(sender, steps);
        bool added = false;
        foreach (WorldFirePatch patch in patches)
        {
            if (_links.Contains(patch.Number) || _failed.Contains(patch.Number)
                || ArcRoutes.Distance(patch.Location, player.RelevancePosition) > patch.Arc.Class.NetCullDistance)
            {
                continue;
            }

            if (_links.FreeChannel() is not { } channel)
            {
                break;
            }

            _export ??= sender.Queue(ArcFirePatchBunches.ExportBunch());
            _links.Set(patch.Number, new PatchLink(ActorChannelStage.Exporting, channel, _export, 0));
            added = true;
        }

        if (added)
        {
            _links.Advance(sender, steps);
        }
    }

    // A patch's channel on this connection: its stage, the bunch it waits for and how many flames it told of.
    private readonly record struct PatchLink(ActorChannelStage Stage, int Channel, ReliableKey? Key, int Flames) : IActorChannelLink;

    // What a patch's channel sends: the actor, then its flames as they settle. The calls keep their order on the channel, so
    // they need not wait until the client has the actor.
    private readonly struct PatchSteps(PlayerFirePatches owner, IPlayerChannelsContext player) : IActorChannelSteps<PatchLink>
    {
        private ReplicationContext Replication => player.Raid.State.Replication;

        public bool Waits(ReliableSender sender, int index, PatchLink link) => link.Key is { } key && sender.Pending(key);

        // Out before its channel opened: this client does not get it.
        public bool Abandons(int index, PatchLink link) => link.Stage == ActorChannelStage.Exporting && (Patch(index) is null || owner._failed.Contains(index));

        public PatchLink Spawn(ReliableSender sender, int index, PatchLink link)
        {
            WorldFirePatch patch = Patch(index)!;
            sender.Queue(ArcFirePatchBunches.OpenBunch(Replication, patch, link.Channel, sender.NextSequence(link.Channel), player.HasArc(patch.Arc.Index)));
            return Tell(sender, patch, link with { Stage = ActorChannelStage.Open, Key = null });
        }

        public PatchLink Name(ReliableSender sender, int index, PatchLink link) => link with { Stage = ActorChannelStage.Open, Key = null };

        public PatchLink Fill(ReliableSender sender, int index, PatchLink link) => link with { Stage = ActorChannelStage.Open, Key = null };

        public PatchLink Update(ReliableSender sender, int index, PatchLink link, bool waiting)
        {
            if (Patch(index) is { } patch && !owner._failed.Contains(index))
            {
                return Tell(sender, patch, link);
            }

            sender.Queue(ArcFirePatchBunches.EndBunch(Replication, link.Channel));
            return link with { Stage = ActorChannelStage.Closing, Key = sender.Queue(Bunches.Close(link.Channel, Bunches.Destroyed)) };
        }

        public void Closed(int index, PatchLink link)
        {
        }

        private PatchLink Tell(ReliableSender sender, WorldFirePatch patch, PatchLink link)
        {
            for (int flame = link.Flames; flame < patch.Flames.Count; flame++)
            {
                sender.Queue(ArcFirePatchBunches.FlameBunch(Replication, patch.Flames[flame], link.Channel));
            }

            return link with { Flames = patch.Flames.Count };
        }

        private WorldFirePatch? Patch(int number) => player.Raid.Arcs.FirePatches.FirstOrDefault(patch => patch.Number == number);
    }
}
