using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Players;

/// <summary>
/// The downed raiders' flares as one player sees them: each launcher and each flare relevant to the player (every one, or
/// those within the operator's cull distance, <see cref="WorldFlares.CullDistance"/>) gets its own channel while it
/// exists. A launcher opens
/// attached to its downed character when the client has that character; a flare's movement (and its light's fizzle-out
/// under a ceiling) follows unreliably at the flight's update rate. Channels close when the actor is destroyed or goes out
/// of range; an actor that comes back into range opens again as it is then.
/// </summary>
internal sealed class PlayerFlares : IPlayerFamily
{
    // Actors of the family, by index: two per flare, its launcher then the flare itself.
    private const int ActorsPerFlare = 2;

    private readonly ChannelRange _channels;

    private ActorChannelPool<FlareLink> _links;
    private Dictionary<ulong, ReliableKey> _exports = [];
    private HashSet<int> _failed = [];

    /// <summary>Creates the flares of a connection that has none yet.</summary>
    /// <param name="channels">The channels the launchers and flares share.</param>
    public PlayerFlares(ChannelRange channels)
    {
        _channels = channels;
        _links = new ActorChannelPool<FlareLink>(channels);
    }

    /// <summary>Launcher and flare channels open now (or on the way).</summary>
    public int ChannelsInUse => _links.Count;

    /// <summary>Whether this client has a flare's launcher open.</summary>
    /// <param name="flare">Flare index.</param>
    /// <returns>True from its spawn's delivery until its channel closes.</returns>
    public bool HasLauncher(int flare) => _links.TryGet(flare * ActorsPerFlare, out FlareLink link) && link.Stage == ActorChannelStage.Open;

    /// <summary>Whether this client has a flare open.</summary>
    /// <param name="flare">Flare index.</param>
    /// <returns>True from its spawn's delivery until its channel closes.</returns>
    public bool HasFlare(int flare) => _links.TryGet((flare * ActorsPerFlare) + 1, out FlareLink link) && link.Stage == ActorChannelStage.Open;

    /// <summary>A copy for speculative packet processing.</summary>
    /// <returns>The copy.</returns>
    public PlayerFlares Copy()
    {
        PlayerFlares copy = (PlayerFlares)MemberwiseClone();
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

        foreach ((int actor, FlareLink link) in _links)
        {
            if (link.Channel == channel)
            {
                _failed.Add(actor);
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
        WorldFlares flares = player.Raid.Flares;
        _links.Advance(sender, new FlareSteps(this, player, now));
        Vector3D eye = player.RelevancePosition;
        foreach (WorldFlare flare in flares.All)
        {
            if (now >= flare.LauncherEndsAt && now >= flare.EndsAt)
            {
                continue;
            }

            for (int kind = 0; kind < ActorsPerFlare; kind++)
            {
                int actor = (flare.Index * ActorsPerFlare) + kind;
                if (_links.Contains(actor) || _failed.Contains(actor) || !Relevant(flares, flare, kind == 1, eye, now))
                {
                    continue;
                }

                if (_links.FreeChannel() is not { } channel)
                {
                    _links.Advance(sender, new FlareSteps(this, player, now));
                    return;
                }

                // Both class defaults go once per client.
                ulong[] missing = [.. Roots(flares).Where(root => !_exports.ContainsKey(root))];
                if (missing.Length > 0)
                {
                    ReliableKey key = sender.Queue(flares.ExportBunch(missing));
                    foreach (ulong root in missing)
                    {
                        _exports[root] = key;
                    }
                }

                _links.Set(actor, new FlareLink(ActorChannelStage.Exporting, channel, null));
            }
        }

        _links.Advance(sender, new FlareSteps(this, player, now));
    }

    private static ulong[] Roots(WorldFlares flares) => [flares.LauncherArchetype, flares.FlareArchetype];

    // Whether a launcher or flare exists and, with a cull distance set, lies within it of the player (in three
    // dimensions: the flare climbs hundreds of metres). Without one it is relevant to every player.
    private static bool Relevant(WorldFlares flares, WorldFlare flare, bool isFlare, Vector3D eye, double now)
    {
        if (isFlare ? !WorldFlares.FlareExists(flare, now) : !WorldFlares.LauncherExists(flare, now))
        {
            return false;
        }

        if (flares.CullDistance is not { } cull)
        {
            return true;
        }

        Vector3D at = isFlare ? flares.State(flare, now).Location : flare.LauncherLocation;
        return ArcRoutes.Distance(at, eye) <= cull;
    }

    // A launcher's or flare's channel on this connection: its stage and the bunch it waits for; for a flare, when its
    // movement last went and what it carried.
    private readonly record struct FlareLink(ActorChannelStage Stage, int Channel, ReliableKey? Key) : IActorChannelLink
    {
        public double SentAt { get; init; }

        public FlareState? Sent { get; init; }
    }

    // What a launcher's or flare's channel sends: the class defaults are exported, the actor spawned with its properties
    // (it has no components to name); a flare's channel then carries its movement; the channel closes when the actor is
    // destroyed or out of range.
    private readonly struct FlareSteps(PlayerFlares owner, IPlayerChannelsContext player, double now) : IActorChannelSteps<FlareLink>
    {
        private WorldFlares World => player.Raid.Flares;

        public bool Waits(ReliableSender sender, int index, FlareLink link)
        {
            if (link.Stage != ActorChannelStage.Exporting)
            {
                return link.Key is { } key && sender.Pending(key);
            }

            Dictionary<ulong, ReliableKey> exports = owner._exports;
            return Roots(World).Any(root => sender.Pending(exports[root]));
        }

        // Gone or out of range before its channel opened: this client does not get it now.
        public bool Abandons(int index, FlareLink link) =>
            link.Stage == ActorChannelStage.Exporting && !Relevant(World, Flare(index), IsFlare(index), player.RelevancePosition, now);

        public FlareLink Spawn(ReliableSender sender, int index, FlareLink link)
        {
            WorldFlare flare = Flare(index);
            if (!IsFlare(index))
            {
                return link with
                {
                    Stage = ActorChannelStage.Spawning,
                    Key = sender.Queue(World.LauncherOpenBunch(flare, link.Channel, sender.NextSequence(link.Channel), player.Mapped(flare.Pawn))),
                };
            }

            return link with
            {
                Stage = ActorChannelStage.Spawning,
                Key = sender.Queue(World.FlareOpenBunch(flare, link.Channel, sender.NextSequence(link.Channel), now)),
                SentAt = now,
                Sent = World.State(flare, now),
            };
        }

        // Nothing to name: the channel is open once the client has the spawn.
        public FlareLink Name(ReliableSender sender, int index, FlareLink link) => link with { Stage = ActorChannelStage.Open, Key = null };

        public FlareLink Fill(ReliableSender sender, int index, FlareLink link) => link with { Stage = ActorChannelStage.Open, Key = null };

        public FlareLink Update(ReliableSender sender, int index, FlareLink link, bool waiting)
        {
            WorldFlare flare = Flare(index);
            bool isFlare = IsFlare(index);
            if (isFlare ? !WorldFlares.FlareExists(flare, now) : !WorldFlares.LauncherExists(flare, now))
            {
                return link with { Stage = ActorChannelStage.Closing, Key = sender.Queue(Bunches.Close(link.Channel, Bunches.Destroyed)) };
            }

            if (!Relevant(World, flare, isFlare, player.RelevancePosition, now))
            {
                return link with { Stage = ActorChannelStage.Closing, Key = sender.Queue(Bunches.Close(link.Channel, Bunches.Relevancy)) };
            }

            if (!isFlare || now - link.SentAt < World.UpdateInterval)
            {
                return link;
            }

            // The movement goes while it changes, the light's value while it fizzles out.
            FlareState state = World.State(flare, now);
            bool moved = link.Sent is not { } sent || sent.Location != state.Location || sent.Velocity != state.Velocity;
            if (!moved && state.FizzleOutValue is null)
            {
                return link;
            }

            sender.QueueUnreliable(World.FlareUpdateBunch(state, link.Channel, moved), UnreliableContent.FlareFrame);
            return link with { SentAt = now, Sent = state };
        }

        public void Closed(int index, FlareLink link)
        {
        }

        private static bool IsFlare(int index) => index % ActorsPerFlare == 1;

        private WorldFlare Flare(int index) => World.All[index / ActorsPerFlare];
    }
}
