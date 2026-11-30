using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;

namespace Ares.Raid.World.Actors;

/// <summary>
/// Turns the raid's accepted bullet hits on ARCs into their physical reactions (<see cref="WorldArcs.ApplyBulletHit"/>).
/// A hit's force class is that of the bullets of the shooter's gun in hand (<see cref="BulletImpacts"/>) and its direction
/// the bullet's trace. Its impact point is moved by the way the ARC moved since the shooter's client saw it there, so the
/// hit lands where it struck the ARC. It runs on the raid's network thread, like the ARCs' advance.
/// </summary>
/// <param name="arcs">The raid's ARCs.</param>
/// <param name="impacts">The force class of each firearm's bullets.</param>
/// <param name="firearm">The technical name of a player's gun in hand, by user id; null when none or the player is unknown.</param>
public sealed class ArcHitReactions(WorldArcs arcs, BulletImpacts impacts, Func<long, string?> firearm) : IBulletHitSink
{
    private readonly WorldArcs _arcs = arcs ?? throw new ArgumentNullException(nameof(arcs));
    private readonly BulletImpacts _impacts = impacts ?? throw new ArgumentNullException(nameof(impacts));
    private readonly Func<long, string?> _firearm = firearm ?? throw new ArgumentNullException(nameof(firearm));

    /// <summary>Hits that pushed an ARC.</summary>
    public int Applied { get; private set; }

    /// <inheritdoc />
    public void Hit(BulletHit hit)
    {
        ArgumentNullException.ThrowIfNull(hit);
        if (hit is not { Target: BulletHitTarget.Arc, Arc: { } arc })
        {
            return;
        }

        Double3 start = Double3.From(hit.TraceStart);
        Double3 direction = Double3.From(hit.TraceEnd) - start;
        if (direction.LengthSquared() < 1e-6)
        {
            direction = Double3.From(hit.ImpactPoint) - start;
        }

        Double3 point = Double3.From(hit.ImpactPoint);
        if (hit.ActorLocation is { } seen)
        {
            point += Double3.From(_arcs.Pose(arc).Location) - Double3.From(seen);
        }

        if (_arcs.ApplyBulletHit(arc, point.ToVector3D(), direction.ToVector3D(), _impacts.Of(_firearm(hit.Shooter))))
        {
            Applied++;
        }
    }
}
