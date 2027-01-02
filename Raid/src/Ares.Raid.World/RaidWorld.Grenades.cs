using Ares.Common.Game.Enemies;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.Raid.World;

/// <content>Standard timed grenades thrown by raiders.</content>
public sealed partial class RaidWorld
{
    /// <summary>The standard timed grenades thrown by raiders. Used on the game loop only.</summary>
    public WorldGrenades Grenades { get; }

    /// <summary>What clients are sent about the grenades.</summary>
    public GrenadeBunches GrenadeBunches { get; }

    // Throws a standard timed grenade along the aim, from a little ahead of where a Grappling Hook leaves the raider too.
    internal void ThrowGrenade(RaidPlayer player, ThrownGrenade thrown, CameraView? view, double now)
    {
        Vector3D body = player.Motion?.Motion.Position ?? view?.From ?? default;
        Vector3D direction;
        if (view is { } looks)
        {
            direction = looks.Aim.Rotate(new Vector3D(1, 0, 0));
        }
        else
        {
            double yaw = player.Motion?.Motion.Yaw ?? 0;
            direction = new Vector3D(Math.Cos(yaw), Math.Sin(yaw), 0);
        }

        double length = Math.Sqrt((direction.X * direction.X) + (direction.Y * direction.Y) + (direction.Z * direction.Z));
        Vector3D unit = length > 1e-6
            ? new Vector3D(direction.X / length, direction.Y / length, direction.Z / length)
            : new Vector3D(1, 0, 0);

        CharacterState? character = player.Motion?.Motion.Character;
        double heading = character?.Yaw ?? player.Motion?.Motion.Yaw ?? 0;
        double halfHeight = character?.OnCrouchedCapsule == true ? GroundContactParameters.CrouchedHalfHeight : PlayerStartCapsule.Group.HalfHeight;
        Vector3D hand = GrapplingHookUse.ThrownFrom(body, halfHeight, heading, character?.ShoulderSwapped == true);
        Vector3D velocity = player.Motion?.Motion.Velocity ?? default;
        Vector3D ahead = WorldGrenades.ThrowOffset(unit, heading, velocity);
        Vector3D origin = new(hand.X + ahead.X, hand.Y + ahead.Y, hand.Z + ahead.Z);
        Vector3D taken = WorldGrenades.TakenAlong(unit, character?.Body is { Airborne: true, Touching: false }, velocity);
        Grenades.Throw(PlacedBy(player.Id, origin), thrown.Definition, origin, unit, Radius(thrown.Definition), WorldSeconds(now), thrown.ChargeFactor, taken);
    }

    // A Li'l Smoke Grenade falls from the middle of a raider whose shield broke (Emergency Smoke), and goes off where it lands as one
    // that was thrown.
    private void DropSmoke(RaidPlayer player, double world)
    {
        if (player.ShieldBreakSmoke?.Take() != true || player.Motion?.Motion is not { } motion
            || !GameData.Data.Items.ThrowablesByTechnicalName.TryGetValue(ThrownItems.SmallSmoke.TechnicalName, out ThrowableDefinition? smoke))
        {
            return;
        }

        Vector3D middle = motion.Position with { Z = motion.Position.Z + MeleePose.Centre(motion.Character?.OnCrouchedCapsule == true) };
        Rotator facing = new(0, double.RadiansToDegrees(motion.Yaw ?? 0), 0);
        _ = Grenades.Drop(PlacedBy(player.Id, middle), smoke, smoke.TechnicalName, middle, facing, Radius(smoke), world);
    }

    // How far a throwable's body, which it shares with the item on the ground, reaches from its centre.
    internal double Radius(ThrowableDefinition throwable) =>
        GameData.Data.Items.PickupBodies.TryGetValue(throwable.TechnicalName, out PickupBody? body) && !body.Points.IsEmpty
            ? body.Points.Max(point => ArcRoutes.Distance(point, body.CenterOfMass))
            : 0;

    // What raiders launched or threw that still flies, which ARCs shield themselves against.
    private (Vector3D Place, double Speed)[] ThrownNow() =>
    [
        .. Rounds.InFlight,
        .. Grenades.All.Where(static grenade => grenade.Ball is not null).Select(static grenade => (grenade.Location, ArcRoutes.Distance(grenade.Velocity, default))),
        .. ThrownMissiles.Flying.Select(static missile => (missile.Location, ArcRoutes.Distance(missile.Velocity, default))),
    ];

    // Returns the earliest entry point along [from, to] where a throwable first touches a raider (other than its thrower, or than their squad) or an ARC.
    private ThrownHit? HitBody(Vector3D from, Vector3D to, double radius, RoundShooter owner, bool foesOnly = false) => MeetBody(from, to, radius, owner, foesOnly);

    // Has a sticky throwable stick to the first ARC or raider of another squad on its way: it goes along with them from there, and an ARC
    // learns who threw it. A lure sticks to no raider, and no ARC learns whose it is.
    private StuckTo? StickTo(Vector3D from, Vector3D to, RaidGrenade grenade)
    {
        RoundShooter owner = grenade.Owner;
        if (MeetBody(from, to, grenade.Radius, owner, foesOnly: true, arcsOnly: grenade.IsLure) is not { Point: var point, Target: var target, Arc: var arc }
            || Place() is not var (at, facing))
        {
            return null;
        }

        if (arc is { } alerted && !grenade.IsLure && !owner.Vanished)
        {
            Arcs.Provoke(Arcs.All[alerted], owner.Target, owner.Location, Clock());
        }

        Vector3D offset = facing.Unrotate(Difference(point, at));
        return new StuckTo(point, () => Place() is var (now, turned) ? Sum(now, turned.Rotate(offset)) : null) { Arc = arc };

        // Where whoever it sticks to is and faces; null once they are gone.
        (Vector3D At, Rotator Facing)? Place()
        {
            if (arc is not { } index)
            {
                return PlayerOf(target)?.Motion is { } motion ? (motion.Motion.Position, new Rotator(0, double.RadiansToDegrees(motion.Motion.Yaw ?? 0), 0)) : null;
            }

            ArcPose pose = Arcs.Pose(Arcs.All[index]);
            return (pose.Location, new Rotator(double.RadiansToDegrees(pose.Pitch), double.RadiansToDegrees(pose.Yaw), double.RadiansToDegrees(pose.Roll)));
        }
    }

    private static Vector3D Difference(Vector3D a, Vector3D b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

    private static Vector3D Sum(Vector3D a, Vector3D b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

    // The first raider (by their target) or ARC (by its index) a throwable touches on its way, and where.
    private ThrownHit? MeetBody(Vector3D from, Vector3D to, double radius, RoundShooter owner, bool foesOnly, bool arcsOnly = false)
    {
        double nearest = double.PositiveInfinity;
        ThrownHit? met = null;
        foreach (ArcSensedPlayer player in arcsOnly ? [] : SensedPlayers())
        {
            if (player.Target == owner.Target || player.Status is not (PlayerStateStatus.Alive or PlayerStateStatus.Dbno)
                || (foesOnly && PlayerOf(player.Target) is { } other && AreFriends(owner.Id, other.Id)))
            {
                continue;
            }

            double halfHeight = ArcBlast.HalfHeight(PlayerStartCapsule.Group, player);
            Vector3D middle = player.Location with { Z = player.Location.Z + halfHeight };
            Near(ArcGunnery.CapsuleEntry(from, to, middle, PlayerStartCapsule.Group.Radius + radius, halfHeight + radius)?.Point, player.Target, null);
        }

        foreach (ArcBlastBody arc in Arcs.Bodies)
        {
            // The ball around a big one reaches far beyond its parts.
            Near(arc.Hull is { } hull
                ? hull.Meet(from, to, radius)?.Point.ToVector3D()
                : ArcGunnery.CapsuleEntry(from, to, arc.Centre, arc.Radius + radius, arc.Radius + radius)?.Point, 0, arc.Index);
        }

        return met;

        void Near(Vector3D? entry, ulong target, int? arc)
        {
            if (entry is { } point && ArcRoutes.Distance(from, point) is var distance && distance < nearest)
            {
                (nearest, met) = (distance, new ThrownHit(point, target, arc));
            }
        }
    }

    // Applies blast damage, stuns and radial pushback when a throwable detonates.
    private void Detonate(RaidGrenade grenade)
    {
        // Heard first: an ARC that it hits looks for who threw it instead.
        Hear(grenade.Definition.Noise ?? ThrownItems.Of(grenade.Definition.TechnicalName)?.Noise, grenade.Location);
        CreditHit(grenade.Owner, grenade.Definition.TechnicalName, grenade.Met);
        if (grenade.Definition.Blast is { Damage: { } damage } blast)
        {
            Hurt(grenade.Owner, grenade.Item, grenade.Location, blast.Area, damage, blast.HurtsOwner,
                grenade.Definition.PlayerDamageFactor ?? 1, thrown: grenade.Index);
        }

        if (grenade.Definition.Blast is { Effects.Count: > 0 } shock)
        {
            Stun(grenade.Owner.Id, grenade.Location, shock);
        }

        if (grenade.Definition.Push is { } push)
        {
            Shove(grenade.Owner.Id, grenade.Location, push, throughWalls: grenade.Definition.Blast is { Area.Occluded: false });
        }

        if (grenade.Definition.Tether is { } tether)
        {
            Yank(grenade, tether);
        }

        // A grenade of gas or smoke turns into its cloud itself. Others leave something where they were, such as fire.
        if (GasClouds.Of(grenade.Definition.ThrowActorClass) is { } cloud)
        {
            Leave(cloud.CloudClass, grenade.Location with { Z = grenade.Location.Z + cloud.Above }, grenade.Owner, grenade.Item, WorldSeconds(Clock()));
        }
        else if (grenade.Definition.Leaves is { } left)
        {
            Leave(left, grenade.Location, grenade.Owner, grenade.Item, WorldSeconds(Clock()));
        }

        Launch(grenade);
    }

    // Pulls raiders and ARCs with a Yank Grenade's rope. When stuck to a body, pulls that body toward the thrower; when stuck
    // to a surface, pulls nearby raiders and ARCs within NearbyRadius toward the landing point.
    private void Yank(RaidGrenade grenade, ThrowableTether tether)
    {
        if (grenade.Holder is { } stuck)
        {
            Vector3D anchor = grenade.Owner.Location;
            if (stuck.Arc is { } arcIndex)
            {
                WorldArc arc = Arcs.All[arcIndex];
                Vector3D arcPos = Arcs.Pose(arc).Location;
                Push pull = KnockbackMovement.Pull(arcPos, anchor, tether.Force);
                if (pull.Counts)
                {
                    Arcs.ApplyBulletHit(arc, arcPos, pull.Direction, pull.Strength);
                }
            }
            else if (Arcs.Around(grenade.Location, tether.NearbyRadius, throughWalls: false) is { } near)
            {
                foreach (ReachedPlayer reached in near.Players)
                {
                    if (Unsheltered(reached.Target) is not { } player || !CanHinder(grenade.Owner.Id, player))
                    {
                        continue;
                    }

                    Vector3D pos = player.Motion?.Motion.Position ?? grenade.Location;
                    player.Shove(KnockbackMovement.Pull(pos, anchor, tether.Force));
                }
            }

            return;
        }

        if (Arcs.Around(grenade.Location, tether.NearbyRadius, throughWalls: false) is not { } reach)
        {
            return;
        }

        foreach (ReachedPlayer reached in reach.Players)
        {
            if (Unsheltered(reached.Target) is not { } player || !CanHinder(grenade.Owner.Id, player))
            {
                continue;
            }

            Vector3D towardAnchor = new(-reached.Way.X, -reached.Way.Y, -reached.Way.Z);
            player.Shove(new Push(tether.Force, towardAnchor));
        }

        foreach (ReachedArc reached in reach.Arcs)
        {
            Vector3D towardAnchor = new(-reached.Way.X, -reached.Way.Y, -reached.Way.Z);
            Vector3D arcPoint = Sum(grenade.Location, reached.Way);
            Arcs.ApplyBulletHit(Arcs.All[reached.Index], arcPoint, towardAnchor, tether.Force);
        }
    }

    // ARCs near enough hear a throwable, or what came out of it, go off.
    private void Hear(string? noise, Vector3D place)
    {
        if (noise is not null)
        {
            Arcs.HearWorldNoise(ArcWorldNoise.Throwable, place, Clock(), GunshotLoudness.Reach(noise));
        }
    }
}
