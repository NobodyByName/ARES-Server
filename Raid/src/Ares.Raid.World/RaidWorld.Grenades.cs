using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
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
            double yaw = (player.Motion?.Motion.Yaw ?? 0) * (Math.PI / 180.0);
            direction = new Vector3D(Math.Cos(yaw), Math.Sin(yaw), 0);
        }

        double length = Math.Sqrt((direction.X * direction.X) + (direction.Y * direction.Y) + (direction.Z * direction.Z));
        Vector3D unit = length > 1e-6
            ? new Vector3D(direction.X / length, direction.Y / length, direction.Z / length)
            : new Vector3D(1, 0, 0);

        CharacterState? character = player.Motion?.Motion.Character;
        double heading = character?.Yaw ?? (player.Motion?.Motion.Yaw ?? 0) * (Math.PI / 180.0);
        double halfHeight = character?.OnCrouchedCapsule == true ? GroundContactParameters.CrouchedHalfHeight : PlayerStartCapsule.Group.HalfHeight;
        Vector3D hand = GrapplingHookUse.ThrownFrom(body, halfHeight, heading, character?.ShoulderSwapped == true);
        Vector3D velocity = player.Motion?.Motion.Velocity ?? default;
        Vector3D ahead = WorldGrenades.ThrowOffset(unit, heading, velocity);
        Vector3D origin = new(hand.X + ahead.X, hand.Y + ahead.Y, hand.Z + ahead.Z);
        Vector3D taken = WorldGrenades.TakenAlong(unit, character?.Body is { Airborne: true, Touching: false }, velocity);
        Grenades.Throw(PlacedBy(player.Id, origin), thrown.Definition, origin, unit, Radius(thrown.Definition), WorldSeconds(now), thrown.ChargeFactor, taken);
    }

    // How far a throwable's body, which it shares with the item on the ground, reaches from its centre.
    internal double Radius(ThrowableDefinition throwable) =>
        GameData.Data.Items.PickupBodies.TryGetValue(throwable.TechnicalName, out PickupBody? body) && !body.Points.IsEmpty
            ? body.Points.Max(point => ArcRoutes.Distance(point, body.CenterOfMass))
            : 0;

    // Returns the earliest point along [from, to] where an impact throwable touches a raider (other than its thrower) or an ARC.
    private Vector3D? HitBody(Vector3D from, Vector3D to, double radius, RoundShooter owner)
    {
        Double3 start = Double3.From(from);
        Double3 way = Double3.From(to) - start;
        double squared = way.LengthSquared();
        double earliest = double.PositiveInfinity;
        Double3 hitAt = default;

        foreach (ArcSensedPlayer player in SensedPlayers())
        {
            if (player.Target == owner.Target || player.Status is not (PlayerStateStatus.Alive or PlayerStateStatus.Dbno))
            {
                continue;
            }

            double halfHeight = ArcBlast.HalfHeight(PlayerStartCapsule.Group, player);
            Double3 middle = Double3.From(player.Location) + new Double3(0, 0, halfHeight);
            double along = squared > 0 ? Math.Clamp(Double3.Dot(middle - start, way) / squared, 0, 1) : 0;
            Double3 ball = start + (way * along);
            double halfAxis = Math.Max(halfHeight - PlayerStartCapsule.Group.Radius, 0);
            Double3 axis = middle with { Z = Math.Clamp(ball.Z, middle.Z - halfAxis, middle.Z + halfAxis) };
            if ((axis - ball).Length() > PlayerStartCapsule.Group.Radius + radius || along >= earliest)
            {
                continue;
            }

            earliest = along;
            hitAt = ball;
        }

        foreach (ArcBlastBody arc in Arcs.Bodies)
        {
            Double3 centre = Double3.From(arc.Centre);
            double along = squared > 0 ? Math.Clamp(Double3.Dot(centre - start, way) / squared, 0, 1) : 0;
            Double3 ball = start + (way * along);
            if ((centre - ball).Length() > arc.Radius + radius || along >= earliest)
            {
                continue;
            }

            earliest = along;
            hitAt = ball;
        }

        return double.IsFinite(earliest) ? hitAt.ToVector3D() : null;
    }

    // Applies blast damage and radial pushback when a throwable detonates.
    private void Detonate(RaidGrenade grenade)
    {
        if (grenade.Definition.Blast is { Damage: { } damage } blast)
        {
            Hurt(grenade.Owner, grenade.Definition.TechnicalName, grenade.Location, blast.Area, damage, blast.HurtsOwner);
        }

        if (grenade.Definition.Push is { } push)
        {
            Shove(grenade.Location, push, GameData.Mines.PushesThroughWalls);
        }
    }
}
