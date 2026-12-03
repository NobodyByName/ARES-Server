using System.Numerics;
using Ares.Common.GameData;
using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

// The ARCs' bullets as this client sees them, whether it has the ARC or not: each bullet whose muzzle lies within the
// ARC's bullet effect range of the client is spawned on the client's own bullet proxy, which flies its tracer, and each
// world impact within the impact effect range plays its effect when the bullet arrives. Both are unreliable: a lost
// bullet or impact is not sent again.
internal sealed partial class PlayerArcs
{
    // Most impacts waiting for their bullet to arrive; the oldest are dropped.
    private const int MaxPendingImpacts = 64;

    // Position in each ARC's fire log up to which this client has its bullets, by ARC index; none before its first service.
    private List<long>? _shotCursors;

    // The bunch naming the controller's bullet proxy and the projectile classes; none before the first bullet near the client.
    private ReliableKey? _proxyKey;

    // The capability each ARC last started a pattern of, by ARC index: its bullets are that weapon's.
    private Dictionary<int, byte> _firing = [];

    private List<PendingImpact> _impacts = [];

    private void CopyShots(PlayerArcs copy)
    {
        copy._shotCursors = _shotCursors is null ? null : [.. _shotCursors];
        copy._firing = new Dictionary<int, byte>(_firing);
        copy._impacts = [.. _impacts];
    }

    // The bullets and impacts the ARCs fired since the last service. ARCs there at the client's first service start after
    // what they fired before; an ARC spawned later from its first message.
    private void ServiceShots(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        WorldArcs arcs = player.Raid.Arcs;
        IReadOnlyList<WorldArc> all = arcs.All;
        bool started = _shotCursors is not null;
        _shotCursors ??= [];
        while (_shotCursors.Count < all.Count)
        {
            _shotCursors.Add(started ? 0 : arcs.FireLog(all[_shotCursors.Count]).End);
        }

        for (int index = 0; index < all.Count; index++)
        {
            WorldArc arc = all[index];
            ArcFireLog log = arcs.FireLog(arc);
            if (_shotCursors[index] >= log.End)
            {
                continue;
            }

            (double bulletRange, double impactRange) = arcs.ShotAudience(arc);
            // The proxy is named while an ARC near enough to shoot at the client gets ready, ahead of its bullets.
            bool near = ArcRoutes.Distance(arcs.Pose(arc).Location, player.RelevancePosition) <= bulletRange;
            foreach (ArcFireMessage message in log.Since(_shotCursors[index]))
            {
                switch (message)
                {
                    case ArcShotMessage shot:
                        Shoot(player, sender, arc, shot, bulletRange, impactRange);
                        continue;
                    case ArcActivationMessage activation:
                        _firing[index] = activation.Activation.CapabilityId;
                        break;
                }

                if (near)
                {
                    _ = ProxyNamed(player, sender);
                }
            }

            _shotCursors[index] = log.End;
        }

        SendImpacts(player, sender, now);
    }

    // One bullet: its effect when its muzzle is near enough, and its impact, if any, kept until the bullet arrives. The
    // effect names the ARC as the shooter only when the client has the ARC, and no shooter otherwise.
    private void Shoot(IPlayerChannelsContext player, ReliableSender sender, WorldArc arc, ArcShotMessage shot, double bulletRange, double impactRange)
    {
        if (Projectile(player.Raid, arc) is not { } projectile)
        {
            return;
        }

        if (ArcRoutes.Distance(shot.Start, player.RelevancePosition) <= bulletRange && ProxyNamed(player, sender))
        {
            NetObjectReference firedBy = Has(arc.Index) ? new NetObjectReference(arc.Guid) : NetObjectReference.None;
            Vector3 start = new((float)shot.Start.X, (float)shot.Start.Y, (float)shot.Start.Z);
            BulletSpawnEffect effect = new(projectile, start, shot.Velocity, shot.Range, shot.GravityScale, ArcWeaponDefaults.BulletTraceChannel, firedBy);
            sender.QueueUnreliable(Bunches.Actor(ChannelLayout.Controller, new StableSubobjectContent(player.Player.BulletProxy, effect.ToBlock()).Write));
        }

        if (shot.Impact is not { } impact)
        {
            return;
        }

        float speed = shot.Velocity.Length();
        double arrival = shot.Time + (speed > 0 ? ArcRoutes.Distance(shot.Start, impact.Point) / speed : 0);
        if (_impacts.Count >= MaxPendingImpacts)
        {
            _impacts.RemoveAt(0);
        }

        BulletHitData data = new(projectile, impact.Point, QuantizedDirection.Compress(impact.Normal), QuantizedDirection.Compress(impact.Direction),
            NetObjectReference.None, true);
        _impacts.Add(new PendingImpact(arrival, impactRange, data));
    }

    // The impacts whose bullets have arrived, to the client when it is near enough to them then.
    private void SendImpacts(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        List<PendingImpact> waiting = [];
        foreach (PendingImpact impact in _impacts)
        {
            if (impact.At > now)
            {
                waiting.Add(impact);
            }
            else if (ArcRoutes.Distance(impact.Data.ImpactPoint, player.RelevancePosition) <= impact.Range && ProxyNamed(player, sender))
            {
                ActorContentBlock call = new BulletHitEffect(impact.Data).ToBlock();
                sender.QueueUnreliable(Bunches.Actor(ChannelLayout.Controller, new StableSubobjectContent(player.Player.BulletProxy, call).Write));
            }
        }

        _impacts = waiting;
    }

    /// <summary>
    /// How the client can name what dealt a hit: the ARC while the client has it, the projectile's class default object once
    /// the client has the projectile names (queued the first time); none otherwise.
    /// </summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="sender">The connection's sender.</param>
    /// <param name="source">Where the hit came from.</param>
    /// <returns>The instigator and the causer.</returns>
    public (NetObjectReference Instigator, NetObjectReference Causer) HitNames(IPlayerChannelsContext player, ReliableSender sender, PlayerHitSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        NetObjectReference instigator = source.Arc is { } arc && Has(arc) ? new NetObjectReference(source.Instigator) : NetObjectReference.None;
        NetObjectReference causer = source.ProjectileClass is { } projectile && ProxyNamed(player, sender)
            ? new NetObjectReference(player.Raid.ArcProjectiles.Default(projectile))
            : NetObjectReference.None;
        return (instigator, causer);
    }

    // Whether the client has the controller's bullet proxy, the projectile classes and their default objects named; the
    // first time, the names are queued.
    private bool ProxyNamed(IPlayerChannelsContext player, ReliableSender sender)
    {
        if (_proxyKey is { } key)
        {
            return !sender.Pending(key);
        }

        WorldPlayer named = player.Player;
        ArcProjectiles projectiles = player.Raid.ArcProjectiles;
        ObjectExports exports = new([.. player.Raid.State.BulletProxyExports(named).Records.Values, .. projectiles.Exports.Records.Values]);
        _proxyKey = sender.Queue(Bunches.Exports(exports, [named.BulletProxy, .. projectiles.Classes, .. projectiles.Defaults]));
        return false;
    }

    // The projectile class of the ARC's bullets: that of the weapon it last started a pattern of, else of its first weapon;
    // none for an ARC without weapons.
    private NetObjectReference? Projectile(RaidWorld raid, WorldArc arc)
    {
        if (!raid.GameData.Data.ArcWeapons.ByClass.TryGetValue(arc.Class.Class.Class, out ArcWeaponSet? set) || set.Weapons.Count == 0)
        {
            return null;
        }

        ArcWeapon weapon = _firing.TryGetValue(arc.Index, out byte capability)
            ? set.Weapons.FirstOrDefault(candidate => candidate.CapabilityId == capability) ?? set.Weapons[0]
            : set.Weapons[0];
        return new NetObjectReference(raid.ArcProjectiles.Class(weapon.Ability.ProjectileClass));
    }

    // A world impact waiting for its bullet: when it arrives, the range within which clients see it, and its effect.
    private readonly record struct PendingImpact(double At, double Range, BulletHitData Data);
}
