using System.Globalization;
using Ares.Common.Game.Enemies;
using Ares.Common.Game.Players;
using Ares.Common.GameData;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Physics;
using Ares.Structs.Game.World;

namespace Ares.Raid.World;

/// <content>The mines raiders put down.</content>
public sealed partial class RaidWorld
{
    /// <summary>The mines raiders put down. Used on the game loop only.</summary>
    public WorldMines Mines { get; }

    /// <summary>What clients are sent about the mines.</summary>
    public MineBunches MineBunches { get; }

    // Where a raider who looks somewhere can put a mine or a beacon down; null while the client says no view, or in a raid without collision.
    internal MinePlacing? PlacingFor(CameraView? view, double now) =>
        view is { } looks && Collision is not null ? new MinePlacing(Collision, looks, StandingRaiders, WorldSeconds(now), Beacons.Standing(WorldSeconds(now))) : null;

    // Sets up a mine a raider put down.
    internal void PutDown(RaidPlayer player, PlacedMine placed, double now)
    {
        WorldPlayer? world = State.FindPlayer(player.Id);
        Vector3D from = player.Motion?.Motion.Position ?? placed.Place.Location;
        Mines.Place(new RoundShooter(player.Id, checked((uint)(world?.Pawn ?? 0)), world?.AiTarget ?? 0, from, player.Vanished), placed, WorldSeconds(now));
    }

    // The mine a client names by its actor or by the interaction that disarms it.
    internal RaidMine? MineOf(ulong guid, bool interaction) =>
        MineBunches.IndexOf(guid, interaction) is { } index && index < Mines.All.Count ? Mines.All[index] : null;

    // Whether two raiders are the same or in one squad.
    internal bool AreFriends(long owner, long other) => owner == other
        || (State.FindPlayer(owner) is { } first && State.FindPlayer(other) is { } second && first.Squad == second.Squad);

    // The middles of the characters that are not down.
    private IEnumerable<Vector3D> StandingRaiders() => SensedPlayers().Where(player => player.Status == PlayerStateStatus.Alive).Select(Middle);

    private static Vector3D Middle(ArcSensedPlayer player) =>
        player.Location with { Z = player.Location.Z + ArcBlast.HalfHeight(PlayerStartCapsule.Group, player) };

    private List<MineVisitor> MineVisitors() =>
    [
        .. SensedPlayers().Where(player => player.Status is PlayerStateStatus.Alive or PlayerStateStatus.Dbno).Select(player => new MineVisitor(PlayerOf(player.Target)?.Id ?? 0,
            Middle(player), PlayerStartCapsule.Group.Radius, ArcBlast.HalfHeight(PlayerStartCapsule.Group, player), ArcRoutes.Distance(default, player.Velocity))),
        .. Arcs.Bodies.Select(arc => new MineVisitor(null, arc.Centre, arc.Radius, arc.Radius, ArcRoutes.Distance(default, arc.Velocity))),
    ];

    // Lands a bullet that hit neither an ARC nor a player on the mine it hit, if it did.
    private void HitMine(BulletHit hit)
    {
        if (MineOf(hit.Actor, interaction: false) is not { } mine || hit.Shot is not { Damage: { Damage.Physical: > 0 } damage })
        {
            return;
        }

        double falloff = ArcDamageCalculator.Falloff(GameData.ArcDamage, damage, ArcRoutes.Distance(Shooter(hit)?.Location ?? hit.TraceStart, hit.ImpactPoint));
        Mines.Hit(mine.Index, damage.Damage.Physical * falloff, hit.Shooter, WorldSeconds(hit.At));
    }

    // What a mine does to those around it as it bursts.
    private void Burst(RaidMine mine)
    {
        if (mine.Mine.Burst.Blast is { Damage: { } damage } blast)
        {
            Hurt(mine, blast, damage);
        }

        if (mine.Mine.Burst.Blast is { Effects.Count: > 0 } shock)
        {
            Stun(mine, shock);
        }

        if (mine.Mine.Burst.Push is { } push)
        {
            Shove(mine, push);
        }

        if (GasClouds.Of(mine.Mine.Burst.Leaves) is { } cloud)
        {
            Gas.Spread(cloud, mine.Location, mine.Since);
        }
    }

    // Stuns the raiders and ARCs around a mine that applies such effects. An ARC does not learn from it whose mine it was.
    private void Stun(RaidMine mine, JumpMineBlast blast)
    {
        bool raiders = blast.Effects.Contains(ElectrifiedEffects.JoltMineStun.EffectClass, StringComparer.Ordinal);
        bool arcs = blast.Effects.Contains(GameNames.ElectrifiedEffects.StrongArcStun, StringComparer.Ordinal);
        BlastReach? reach = raiders || arcs ? Arcs.Around(mine.Location, blast.Area.Radius, !blast.Area.Occluded) : null;
        double now = Clock();
        foreach (ReachedPlayer reached in raiders ? reach?.Players ?? [] : [])
        {
            if (Unsheltered(reached.Target) is { } player && (blast.HurtsOwner || player.Id != mine.Owner.Id))
            {
                player.Electrification.Electrify(WorldSeconds(now), ElectrifiedEffects.JoltMineStun);
            }
        }

        ArcStunRules rules = GameData.Mines.ArcStun;
        foreach (ReachedArc reached in arcs ? reach?.Arcs ?? [] : [])
        {
            Arcs.Stun(Arcs.All[reached.Index], now + rules.Seconds, rules.Thrust);
        }
    }

    // Pushes everyone around a mine away from it, its owner and their squad too. An ARC does not learn from it whose mine it was.
    private void Shove(RaidMine mine, JumpMinePush push)
    {
        double radius = ForceMagnitudes.Radius(push.Reach);
        if (Arcs.Around(mine.Location, radius, GameData.Mines.PushesThroughWalls) is not { } reach)
        {
            return;
        }

        BlastPush strength = push.Weakens ? BlastPush.Even(radius, push.Force, ForceMagnitude.VerySmall) : new BlastPush(radius, [new BlastPushStep(double.PositiveInfinity, push.Force)]);
        foreach (ReachedPlayer reached in reach.Players)
        {
            Unsheltered(reached.Target)?.Shove(new Push(strength.At(Double3.From(reached.Way).Length()), reached.Way));
        }

        foreach (ReachedArc reached in reach.Arcs)
        {
            Double3 way = Double3.From(reached.Way);
            Arcs.ApplyBulletHit(Arcs.All[reached.Index], (Double3.From(mine.Location) + way).ToVector3D(), reached.Way, strength.At(way.Length()));
        }
    }

    // The player behind a target, for what a mine does besides damage; null for one the pod of an extraction capsule shelters.
    private RaidPlayer? Unsheltered(ulong target) => PlayerOf(target) is { Sheltered: false } player ? player : null;

    // The damage of a mine's burst.
    private void Hurt(RaidMine mine, JumpMineBlast blast, ArcAttackDamage damage)
    {
        ArcExplosion explosion = new(0, mine.Mine.TechnicalName, [], 0, false, "", 0, 0, "", 0, "", [damage], blast.Area, []);
        foreach ((ulong target, _, PlayerHit hit, Vector3D toward) in Arcs.Explode(explosion, mine.Location, mine.Owner, Clock())?.Players ?? [])
        {
            if (PlayerOf(target) is not { } player || (player.Id == mine.Owner.Id && !blast.HurtsOwner))
            {
                continue;
            }

            PlayerHitSource shown = new(mine.Owner.Pawn, null, null, mine.Location, mine.Location, new Vector3D(-toward.X, -toward.Y, -toward.Z),
                GameData.Data.Names.ExplosiveDamageTag);
            PlayerDamage.Apply(player, hit, string.Create(CultureInfo.InvariantCulture, $"player {mine.Owner.Id} ({mine.Mine.TechnicalName})"), shown,
                attacker: mine.Owner.Id == player.Id ? null : mine.Owner.Id);
        }
    }
}
