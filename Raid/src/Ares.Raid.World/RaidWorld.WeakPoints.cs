using Ares.Common.GameData;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World;

/// <content>
/// What damages the weak points levels place, those aboard the Frigate once it has come down and those inside the fallen
/// Emperor: bullets, whoever fires them, blows and explosions, each with its full damage and wherever it lands on one. Whether
/// fire hurts one is not known: it does not.
/// </content>
public sealed partial class RaidWorld
{
    /// <summary>How clients get the weak points aboard the Frigate, or null in a raid without them.</summary>
    public FrigateWeakPointCatalog? FrigateWeakPointCatalog { get; }

    /// <summary>The weak points aboard the Frigate, or null in a raid without them. Nothing damages one before the ship has come down.</summary>
    internal WeakPointGroup? ShipWeakPoints => field ??= Frigate is { WeakPoints: { } points } ship && FrigateWeakPointCatalog is not null
        ? new WeakPointGroup(Collision, points, 0, points.Places, FrigateWeakPointCatalog.Find, point => ship.Landed(WorldSeconds(Clock())) && points.Vulnerable(point), (point, damage, world) =>
        {
            // A sealed door can open once the last of its own is destroyed.
            if (ship.Landed(WorldSeconds(Clock())) && points.Hurt(point, damage, world))
            {
                FrigateDoors?.DestroyWeakPoint(points.Design[point].Actor);
            }
        })
        : null;

    private WeakPointGroup[] WeakPoints => field ??= [.. new[] { ShipWeakPoints, EmperorWeakPoints }.OfType<WeakPointGroup>()];

    /// <summary>The weak points that a sphere touches on its way and that can take damage.</summary>
    /// <param name="from">Its middle at the start.</param>
    /// <param name="to">Its middle at the end.</param>
    /// <param name="radius">Its radius, in centimetres.</param>
    /// <returns>Each of them.</returns>
    internal IEnumerable<LevelWeakPoint> WeakPointsTouched(Vector3D from, Vector3D to, double radius)
    {
        if (Collision is null)
        {
            yield break;
        }

        foreach (WeakPointGroup group in WeakPoints)
        {
            for (int point = 0; point < group.Count; point++)
            {
                if (group.Vulnerable(point) && Collision.Touches(group.Bodies(point), from, to, radius))
                {
                    yield return new LevelWeakPoint(group, point);
                }
            }
        }
    }

    // The weak point a level places that an object a client hit is, by its network id.
    private LevelWeakPoint? LevelWeakPointOf(ulong actor)
    {
        foreach (WeakPointGroup group in WeakPoints)
        {
            if (group.Find(actor) is { } point)
            {
                return new LevelWeakPoint(group, point);
            }
        }

        return null;
    }

    // Lands a raider's bullet on the weak point their client says it hit, if it landed there.
    private void HurtLevelWeakPoint(BulletHit hit)
    {
        if (LevelWeakPointOf(hit.Actor) is { } point && hit.Shot is { Damage: { Damage.Physical: > 0 } damage }
            && (point.Bodies is not { Count: > 0 } bodies || Collision!.Touches(bodies, hit.ImpactPoint, hit.ImpactPoint, WeakPointMargin)))
        {
            point.Hurt(damage.Damage.Physical * Falloff(hit, damage), WorldSeconds(hit.At));
        }
    }

    // Lands an ARC's bullet that hit the world on the weak point there, if there is one.
    private void HurtLevelWeakPoint(ArcWeapon weapon, ArcBulletImpact impact)
    {
        foreach (LevelWeakPoint point in WeakPointsTouched(impact.Point, impact.Point, SurfaceTolerance).Take(1))
        {
            point.Hurt(weapon.Damage.Amount, WorldSeconds(Clock()));
        }
    }

    // Deals the damage of an explosion to the weak points it reaches, as to a wall of ice.
    private void BlastLevelWeakPoints(ArcExplosion explosion, Vector3D origin)
    {
        if (explosion.Area.ByExposure)
        {
            return;
        }

        foreach (LevelWeakPoint point in WeakPointsTouched(origin, origin, explosion.Area.Radius))
        {
            double share = BlastShare(explosion, origin, point.Group.Place(point.Point), point.Bodies);
            point.Hurt(explosion.Damage.Sum(damage => damage.Amount) * share, WorldSeconds(Clock()));
        }
    }
}
