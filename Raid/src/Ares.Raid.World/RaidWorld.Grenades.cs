using Ares.Raid.World.Actors;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World;

/// <content>Standard timed grenades thrown by raiders.</content>
public sealed partial class RaidWorld
{
    /// <summary>The standard timed grenades thrown by raiders. Used on the game loop only.</summary>
    public WorldGrenades Grenades { get; }

    /// <summary>What clients are sent about the grenades.</summary>
    public GrenadeBunches GrenadeBunches { get; }

    // Throws a standard timed grenade from the shoulder throw position next to the player with charge and ground velocity.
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

        Vector3D origin = WorldGrenades.ShoulderSpawn(body, direction, GameData.Grenades);
        Vector3D groundVelocity = player.Motion?.Motion.Velocity ?? default;
        Grenades.Throw(
            PlacedBy(player.Id, origin),
            thrown.Definition,
            origin,
            direction,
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
