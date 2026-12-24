using System.Numerics;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>
/// Traces an ARC bullet through the static world: the gravity-curved path, cast as straight chords on the bullet trace
/// channel against the complex collision, as the game traces bullets. Each chord spans a fixed flight time, chosen so it
/// strays at most <see cref="ChordSag"/> from the curve; a bullet without gravity is a single ray.
/// </summary>
public static class ArcBulletTrace
{
    /// <summary>Largest distance between a chord and the curved path it stands for, in centimetres.</summary>
    private const double ChordSag = 1;

    /// <summary>
    /// The longest flight time one chord may span: a parabola's chord over time t sags g·t²/8 at its middle. Infinite
    /// without gravity.
    /// </summary>
    /// <param name="gravityZ">Acceleration along Z, in centimetres per second squared.</param>
    /// <returns>The time, in seconds.</returns>
    internal static double StepSeconds(double gravityZ) => Math.Sqrt(8 * ChordSag / Math.Abs(gravityZ));

    /// <summary>Where a bullet first hits the world (gravity-curved path), within its range.</summary>
    /// <param name="collision">The raid's collision.</param>
    /// <param name="start">Muzzle position, world centimetres.</param>
    /// <param name="velocity">Initial velocity, centimetres per second.</param>
    /// <param name="range">Range, centimetres travelled.</param>
    /// <param name="gravityScale">Gravity scale (1 = world gravity).</param>
    /// <returns>The impact, or null when it hits nothing.</returns>
    public static ArcBulletImpact? Trace(CollisionWorld collision, Vector3D start, Vector3 velocity, float range, float gravityScale)
    {
        ArgumentNullException.ThrowIfNull(collision);
        double gravityZ = ArcHoverTuning.GravityZ * gravityScale;
        Double3 current = Double3.From(velocity);
        double speed = current.Length();

        // Without gravity one chord covers the whole range.
        double step = gravityZ != 0 ? StepSeconds(gravityZ) : range / speed;
        if (!double.IsFinite(step) || step <= 0)
        {
            return null;
        }

        Double3 position = Double3.From(start);
        double seconds = 0;
        double left = range;
        while (left > 0)
        {
            Double3 chord = (current * step) + new Double3(0, 0, gravityZ * step * step / 2);
            double length = chord.Length();
            if (length == 0)
            {
                return null;
            }

            double reach = Math.Min(length, left);
            if (collision.Raycast(position.ToVector3D(), chord.ToVector3(), reach, ArcWeaponDefaults.BulletTraceChannel, CollisionComplexity.Complex) is { } hit)
            {
                double flown = step * hit.Distance / length;
                Double3 direction = current + new Double3(0, 0, gravityZ * flown);
                return new ArcBulletImpact(hit.Point, hit.Normal, direction.Normalized().ToVector3(), seconds + flown);
            }

            seconds += step;
            left -= reach;
            position += chord;
            current += new Double3(0, 0, gravityZ * step);
        }

        return null;
    }
}
