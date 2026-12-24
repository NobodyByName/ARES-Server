using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Players;

/// <summary>
/// The ARCs' missiles as one player sees them (<see cref="WorldArcs.Missiles"/>). A missile near enough opens on a channel
/// of its own as soon as it is fired; its class default is named beforehand, once an ARC that fires it is in the raid. Its
/// movement follows unreliably while it flies. When it ends, its last movement goes reliably, since that one makes the
/// client show the explosion, and the channel closes a moment later. The shell of a mortar goes the same way, but as the
/// world item it is (<see cref="ArcShells"/>), and its explosion is a call. So do the shells that burst and their grenades
/// (<see cref="ArcGrenades"/>), which need no component; a grenade's hop is a call too.
/// </summary>
internal sealed class PlayerMissiles : IPlayerFamily
{
    // Seconds between two movements of a missile: thirty a second, with room for an update that comes a little early.
    private const double UpdateInterval = 0.9 / 30;

    // Seconds between two movements of a shell, with the same room.
    private const double ShellUpdateInterval = 0.9 * ArcShells.MovementInterval;

    // Seconds between a missile's end and the close of its channel, for the client to show its explosion.
    private const double CloseDelay = 0.5;

    private readonly ChannelRange _channels;

    private ActorChannelPool<MissileLink> _links;
    private Dictionary<ulong, ReliableKey> _exports = [];
    private HashSet<int> _failed = [];

    /// <summary>Creates the missiles of a connection that has none yet.</summary>
    /// <param name="channels">The channels the missiles share.</param>
    public PlayerMissiles(ChannelRange channels)
    {
        _channels = channels;
        _links = new ActorChannelPool<MissileLink>(channels);
    }

    /// <summary>Missile channels open now (or on the way).</summary>
    public int ChannelsInUse => _links.Count;

    /// <summary>A copy for speculative packet processing.</summary>
    /// <returns>The copy.</returns>
    public PlayerMissiles Copy()
    {
        PlayerMissiles copy = (PlayerMissiles)MemberwiseClone();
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

        foreach ((int missile, MissileLink link) in _links)
        {
            if (link.Channel == channel)
            {
                _failed.Add(missile);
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
        NameClasses(player.Raid, sender);
        MissileSteps steps = new(this, player, now);
        _links.Advance(sender, steps);
        bool added = false;
        foreach (WorldMissile missile in player.Raid.Arcs.Missiles)
        {
            if (missile.EndedAt is not null || _links.Contains(missile.Number) || _failed.Contains(missile.Number) || !Relevant(player, missile))
            {
                continue;
            }

            if (_links.FreeChannel() is not { } channel)
            {
                break;
            }

            _links.Set(missile.Number, new MissileLink(ActorChannelStage.Exporting, channel, null));
            added = true;
        }

        if (added)
        {
            _links.Advance(sender, steps);
        }
    }

    // Names the class defaults of the missiles the raid's ARCs fire.
    private void NameClasses(RaidWorld raid, ReliableSender sender)
    {
        foreach ((ArcClass launcher, IReadOnlyList<string> projectiles) in raid.Arcs.Launchers)
        {
            foreach (string projectile in projectiles)
            {
                ulong archetype = raid.ArcProjectiles.Default(projectile);
                if (!_exports.ContainsKey(archetype) && InRaid(raid.Arcs, launcher))
                {
                    _exports[archetype] = sender.Queue(Bunches.Exports(raid.ArcProjectiles.Exports, [archetype]));
                }
            }
        }
    }

    // Whether the raid has an ARC of a kind now. Only asked until the client has the name.
    private static bool InRaid(WorldArcs arcs, ArcClass kind) => arcs.All.Any(arc => !arc.Destroyed && arc.Class == kind);

    private static bool Relevant(IPlayerChannelsContext player, WorldMissile missile) =>
        ArcRoutes.Distance(missile.Location, player.RelevancePosition) <= ArcMissiles.NetCullDistance;

    // A missile's channel on this connection: its stage and the bunch it waits for, when its movement last went, and when
    // its last one did.
    private readonly record struct MissileLink(ActorChannelStage Stage, int Channel, ReliableKey? Key) : IActorChannelLink
    {
        public double SentAt { get; init; }

        public double? StoppedAt { get; init; }

        public bool Hopped { get; init; }
    }

    // What a missile's channel sends: its component is named and the actor spawned together, then its movement; the channel
    // closes after its end.
    private readonly struct MissileSteps(PlayerMissiles owner, IPlayerChannelsContext player, double now) : IActorChannelSteps<MissileLink>
    {
        private RaidWorld Raid => player.Raid;

        public bool Waits(ReliableSender sender, int index, MissileLink link) =>
            link.Stage == ActorChannelStage.Exporting
                ? Missile(index) is { } missile && (!owner._exports.TryGetValue(Archetype(missile), out ReliableKey named) || sender.Pending(named))
                : link.Key is { } key && sender.Pending(key);

        // Over before its channel opened: this client does not get it.
        public bool Abandons(int index, MissileLink link) =>
            link.Stage == ActorChannelStage.Exporting && (Missile(index) is not { EndedAt: null } missile || !Relevant(player, missile));

        public MissileLink Spawn(ReliableSender sender, int index, MissileLink link)
        {
            WorldMissile missile = Missile(index)!;
            bool named = player.HasArc(missile.Arc.Index);
            if (missile.Kind != MissileKind.Body)
            {
                sender.Queue(missile.Kind == MissileKind.Shell ? ArcShellBunches.ComponentExportBunch(missile) : ArcMissileBunches.ComponentExportBunch(missile));
            }

            int sequence = sender.NextSequence(link.Channel);
            return link with
            {
                Stage = ActorChannelStage.Spawning,
                Key = sender.Queue(missile.Kind switch
                {
                    MissileKind.Shell => ArcShellBunches.OpenBunch(Raid.State.Replication, missile, Archetype(missile), link.Channel, sequence, named),
                    MissileKind.Body => ArcGrenadeBunches.OpenBunch(Raid.State.Replication, missile, Archetype(missile), link.Channel, sequence, named),
                    _ => ArcMissileBunches.OpenBunch(Raid.State.Replication, missile, Archetype(missile), link.Channel, sequence, named),
                }),
                SentAt = now,
                Hopped = missile.Hopped,
            };
        }

        // Its component came with the spawn: the channel is open once the client has that.
        public MissileLink Name(ReliableSender sender, int index, MissileLink link) => link with { Stage = ActorChannelStage.Open, Key = null };

        public MissileLink Fill(ReliableSender sender, int index, MissileLink link) => link with { Stage = ActorChannelStage.Open, Key = null };

        public MissileLink Update(ReliableSender sender, int index, MissileLink link, bool waiting)
        {
            if (Missile(index) is not { } missile || (link.StoppedAt is { } stopped && now - stopped >= CloseDelay))
            {
                return link with { Stage = ActorChannelStage.Closing, Key = sender.Queue(Bunches.Close(link.Channel, Bunches.Destroyed)) };
            }

            if (link.StoppedAt is not null)
            {
                return link;
            }

            if (missile.EndedAt is not null)
            {
                return link with
                {
                    StoppedAt = now,
                    Key = missile.Ending == MissileEnding.Gone ? link.Key : sender.Queue(Explosion(missile, link.Channel)),
                };
            }

            if (!Relevant(player, missile))
            {
                return link with { Stage = ActorChannelStage.Closing, Key = sender.Queue(Bunches.Close(link.Channel, Bunches.Relevancy)) };
            }

            if (missile.Hopped && !link.Hopped)
            {
                link = link with { Hopped = true, SentAt = 0, Key = sender.Queue(ArcGrenadeBunches.HopBunch(Raid.State.Replication, link.Channel)) };
            }

            if (now - link.SentAt < (missile.Kind == MissileKind.Missile ? UpdateInterval : ShellUpdateInterval))
            {
                return link;
            }

            sender.QueueUnreliable(Movement(missile, link.Channel), UnreliableContent.MissileFrame);
            return link with { SentAt = now };
        }

        public void Closed(int index, MissileLink link)
        {
        }

        private ChannelBunch Movement(WorldMissile missile, int channel) => missile.Kind switch
        {
            MissileKind.Shell => ArcShellBunches.MovementBunch(Raid.State.Replication, missile, channel),
            MissileKind.Body => ArcGrenadeBunches.MovementBunch(Raid.State.Replication, missile, channel),
            _ => ArcMissileBunches.MovementBunch(Raid.State.Replication, missile, channel),
        };

        // What shows its end: a missile's last movement, without speed, and for the others a call.
        private ChannelBunch Explosion(WorldMissile missile, int channel) => missile.Kind switch
        {
            MissileKind.Shell => ArcShellBunches.HitBunch(Raid.State.Replication, missile, channel),
            MissileKind.Body => ArcGrenadeBunches.EndBunch(Raid.State.Replication, missile, channel),
            _ => Movement(missile, channel),
        };

        private ulong Archetype(WorldMissile missile) => Raid.ArcProjectiles.Default(missile.ProjectileClass);

        private WorldMissile? Missile(int number) => Raid.Arcs.Missiles.FirstOrDefault(missile => missile.Number == number);
    }
}
