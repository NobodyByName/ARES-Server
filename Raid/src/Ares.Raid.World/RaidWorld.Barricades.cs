using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World;

/// <content>The barricades raiders put down.</content>
public sealed partial class RaidWorld
{
    /// <summary>The barricades raiders put down. Used on the game loop only.</summary>
    public WorldBarricades Barricades { get; }

    /// <summary>What clients are sent about the barricades.</summary>
    public BarricadeBunches BarricadeBunches { get; }

    // Sets up a barricade a raider put down.
    internal void PutDown(RaidPlayer player, PlacedBarricade placed, double now)
    {
        Barricades.Place(PlacedBy(player.Id, placed.Place.Location), placed.Barricade, placed.Place, WorldSeconds(now));
    }

    // The barricade a client names by its actor id.
    internal RaidBarricade? BarricadeOf(ulong guid) =>
        BarricadeBunches.IndexOf(guid) is { } index && index < Barricades.All.Count ? Barricades.All[index] : null;

    // Lands a bullet that hit neither an ARC nor a player on the barricade it hit, if it did.
    private void HitBarricade(BulletHit hit)
    {
        if (BarricadeOf(hit.Actor) is not { } barricade || hit.Shot is not { Damage: { Damage.Physical: > 0 } damage })
        {
            return;
        }

        Barricades.Hit(barricade.Index, damage.Damage.Physical * Falloff(hit, damage), PlacedBy(hit.Shooter, hit.TraceStart), WorldSeconds(hit.At));
    }

    // Lands an ARC's bullet that hit the world on a standing barricade if it intersects its volume.
    private void HurtBarricade(ArcWeapon weapon, ArcBulletImpact impact)
    {
        if (Barricades.Live.Count == 0)
        {
            return;
        }

        Vector3D p = impact.Point;
        Vector3D min = new(p.X - SurfaceTolerance, p.Y - SurfaceTolerance, p.Z - SurfaceTolerance);
        Vector3D max = new(p.X + SurfaceTolerance, p.Y + SurfaceTolerance, p.Z + SurfaceTolerance);
        if (Barricades.BlocksLine(min, max) is not { } index)
        {
            return;
        }

        _ = Barricades.Hit(index, weapon.Damage.Amount, shooter: null, WorldSeconds(Clock()));
    }

    // Deals the damage of an explosion to standing barricades within its radius.
    private void BlastBarricades(ArcExplosion explosion, Vector3D origin)
    {
        if (explosion.Area.ByExposure || Barricades.Live.Count == 0)
        {
            return;
        }

        double world = WorldSeconds(Clock());
        foreach (int index in (int[])[.. Barricades.Live])
        {
            RaidBarricade barricade = Barricades.All[index];
            double distance = ArcRoutes.Distance(origin, barricade.Location);
            if (distance > explosion.Area.Radius)
            {
                continue;
            }

            double share = ArcExplosionRules.Share(explosion.Area, 0, distance);
            double total = explosion.Damage.Sum(d => d.Amount) * share;
            if (total > 0)
            {
                _ = Barricades.Hit(index, total, shooter: null, world);
            }
        }
    }
}
