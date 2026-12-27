using Ares.Raid.World.Actors;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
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

    // Throws a standard timed grenade from GrapplingHookUse.ThrownFrom (shoulder swap + crouch), ~80 cm further along aim.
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

        Vector3D thrownFrom;
        if (player.Motion?.Motion.Character is { } character)
        {
            double halfHeight = character.OnCrouchedCapsule ? GroundContactParameters.CrouchedHalfHeight : PlayerStartCapsule.Group.HalfHeight;
            thrownFrom = GrapplingHookUse.ThrownFrom(body, halfHeight, character.Yaw, character.ShoulderSwapped);
        }
        else
        {
            double yawRadians = (player.Motion?.Motion.Yaw ?? 0) * (Math.PI / 180.0);
            thrownFrom = GrapplingHookUse.ThrownFrom(body, PlayerStartCapsule.Group.HalfHeight, yawRadians, shoulderSwapped: false);
        }

        double forward = GameData.Grenades.ShoulderForward;
        Vector3D origin = new(
            thrownFrom.X + (unit.X * forward),
            thrownFrom.Y + (unit.Y * forward),
            thrownFrom.Z + (unit.Z * forward));
        Vector3D groundVelocity = player.Motion?.Motion.Velocity ?? default;
        Grenades.Throw(
            PlacedBy(player.Id, origin),
            thrown.Definition,
            origin,
            unit,
            WorldSeconds(now),
            thrown.ChargeFactor,
            groundVelocity);
    }

    // Applies blast damage when a standard timed grenade's fuse expires.
    private void Detonate(RaidGrenade grenade)
    {
        if (grenade.Definition.Blast is { Damage: { } damage } blast)
        {
            Hurt(grenade.Owner, grenade.Definition.TechnicalName, grenade.Location, blast.Area, damage, blast.HurtsOwner);
        }
    }
}
