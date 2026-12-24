using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>A way for a shell to its target.</summary>
/// <param name="Muzzle">Where it starts, in world centimetres.</param>
/// <param name="Velocity">Its velocity when it is fired, in centimetres per second.</param>
/// <param name="Seconds">How long it flies.</param>
/// <param name="Angle">The angle it is fired at above the horizontal, in radians.</param>
/// <param name="Target">Where it comes down, in world centimetres.</param>
public readonly record struct ArcMortarShot(Vector3D Muzzle, Vector3D Velocity, double Seconds, double Angle, Vector3D Target);

/// <summary>
/// Finds how a mortar (<see cref="ArcMortar"/>) reaches a target: at the first of its angles at which a shell gets there
/// without passing its fastest speed and without hitting the level on the way. A shell that hits near the target is as good.
/// </summary>
public static class ArcMortarAim
{
    // How far from its target a shell may come down, and how much higher, in centimetres.
    private const double NearDistance = 400;
    private const double NearHeight = 50;

    private const double ToRadians = Math.PI / 180;

    // Angles closer than this are the same, in radians.
    private const double SameAngle = 1e-8;

    /// <summary>The way to a target, trying each angle in turn.</summary>
    /// <param name="mortar">The mortar.</param>
    /// <param name="ability">Its ability: its fastest speed, its gravity and how far in front of the muzzle its shells start.</param>
    /// <param name="muzzle">Its muzzle, in world centimetres.</param>
    /// <param name="target">Where the shell is to come down, in world centimetres.</param>
    /// <param name="collision">The raid's collision; null when nothing is in the way.</param>
    /// <returns>The way, or null when there is none.</returns>
    public static ArcMortarShot? Solve(ArcMortar mortar, ArcProjectileAbility ability, Vector3D muzzle, Vector3D target, CollisionWorld? collision)
    {
        ArgumentNullException.ThrowIfNull(mortar);
        double steepest = mortar.MaxDegrees * ToRadians;
        double raise = mortar.RaisesForHeight ? Math.Max(0, Math.Atan2(target.Z - muzzle.Z, Level(muzzle, target))) : 0;
        bool triedSteepest = false;
        foreach (double degrees in mortar.Angles)
        {
            double angle = Math.Min((degrees * ToRadians) + raise, steepest);
            if (steepest - angle < SameAngle)
            {
                if (triedSteepest)
                {
                    continue;
                }

                triedSteepest = true;
            }

            if (At(mortar, ability, muzzle, target, angle, collision) is { } shot)
            {
                return shot;
            }
        }

        return null;
    }

    /// <summary>The way to a target that moves: the way to where it is, then at the same angle to where it will be, if that is free too.</summary>
    /// <param name="mortar">The mortar.</param>
    /// <param name="ability">Its ability.</param>
    /// <param name="muzzle">Its muzzle, in world centimetres.</param>
    /// <param name="target">Where the target is, in world centimetres.</param>
    /// <param name="velocity">How it moves, in centimetres per second; null not to lead it.</param>
    /// <param name="collision">The raid's collision; null when nothing is in the way.</param>
    /// <returns>The way, or null when there is none.</returns>
    public static ArcMortarShot? Lead(ArcMortar mortar, ArcProjectileAbility ability, Vector3D muzzle, Vector3D target, Vector3D? velocity, CollisionWorld? collision)
    {
        ArgumentNullException.ThrowIfNull(ability);
        if (Solve(mortar, ability, muzzle, target, collision) is not { } shot)
        {
            return null;
        }

        if (velocity is not { } moving)
        {
            return shot;
        }

        double ahead = shot.Seconds * ability.PredictionWeight;
        Vector3D then = new(target.X + (moving.X * ahead), target.Y + (moving.Y * ahead), target.Z + (moving.Z * ahead));
        return At(mortar, ability, muzzle, then, shot.Angle, collision) ?? shot;
    }

    /// <summary>
    /// The way of a grenade that is lobbed (<see cref="ArcMortar.Lob"/>): at the angle at which it comes down nearest to its
    /// target, where a long flight counts as some distance too. It is fired even when every way ends at something before it.
    /// </summary>
    /// <param name="mortar">The mortar.</param>
    /// <param name="ability">Its ability.</param>
    /// <param name="muzzle">Its muzzle, in world centimetres.</param>
    /// <param name="target">Where the grenade is to come down, in world centimetres.</param>
    /// <param name="indoors">Whether something is above the target.</param>
    /// <param name="collision">The raid's collision; null when nothing is in the way.</param>
    /// <returns>The way, or null when no angle gets it that far.</returns>
    public static ArcMortarShot? Lob(ArcMortar mortar, ArcProjectileAbility ability, Vector3D muzzle, Vector3D target, bool indoors, CollisionWorld? collision)
    {
        ArgumentNullException.ThrowIfNull(mortar);
        ArgumentNullException.ThrowIfNull(ability);
        ArcLob lob = mortar.Lob ?? throw new ArgumentException("The mortar does not lob its shells", nameof(mortar));
        double gravity = -ArcHoverTuning.GravityZ * ability.GravityScale;
        ArcMortarShot? best = null;
        double least = double.PositiveInfinity;
        foreach (double degrees in indoors ? lob.IndoorAngles : mortar.Angles)
        {
            if (At(mortar, ability, muzzle, target, degrees * ToRadians, null) is not { } shot)
            {
                continue;
            }

            double off = collision is not null && Hits(shot, mortar, gravity, collision) is { } ball ? ArcRoutes.Distance(ball, target) : 0;
            double cost = off + (lob.FlightBias * shot.Seconds);
            if (cost < least)
            {
                (best, least) = (shot, cost);
            }
        }

        return best;
    }

    /// <summary>
    /// A shot of a mortar whose gun does not turn to it (see <see cref="ArcMortar.AimsGun"/>). Turned from the gun toward the
    /// shot as far as it may leave, it takes the heading it has then and keeps its own pitch and speed, so a steep shot stays
    /// nearer to the gun's heading than the angle alone would ask.
    /// </summary>
    /// <param name="velocity">The shell's velocity.</param>
    /// <param name="gun">Where the gun points.</param>
    /// <param name="degrees">The most it may leave away from there, up or down included.</param>
    /// <returns>The turned velocity.</returns>
    public static Vector3D Within(Vector3D velocity, Vector3D gun, double degrees)
    {
        double away = Math.Acos(Math.Clamp(Double3.Dot(ArcHoverMath.SafeNormal(Double3.From(velocity)), ArcHoverMath.SafeNormal(Double3.From(gun))), -1, 1)) / ToRadians;
        if (away <= degrees)
        {
            return velocity;
        }

        Double3 turned = ArcHoverMath.Rotate(ArcHoverMath.Slerp(Facing(gun), Facing(velocity), degrees / away), new Double3(1, 0, 0));
        double heading = Math.Atan2(turned.Y, turned.X);
        double level = Level(default, velocity);
        return new Vector3D(Math.Cos(heading) * level, Math.Sin(heading) * level, velocity.Z);
    }

    // The rotation that looks along a way, upright.
    private static Quaternion Facing(Vector3D way) =>
        ArcHoverMath.FromRotator(new Rotator(Math.Atan2(way.Z, Level(default, way)) / ToRadians, Math.Atan2(way.Y, way.X) / ToRadians, 0));

    // The way at one angle: the speed that takes the shell through the target, when it can be fired that fast.
    private static ArcMortarShot? At(ArcMortar mortar, ArcProjectileAbility ability, Vector3D muzzle, Vector3D target, double angle, CollisionWorld? collision)
    {
        double far = Level(muzzle, target);
        if (far <= 0)
        {
            return null;
        }

        (double sine, double cosine) = Math.SinCos(angle);
        Vector3D forward = new((target.X - muzzle.X) / far * cosine, (target.Y - muzzle.Y) / far * cosine, sine);
        Vector3D start = Along(muzzle, forward, ability.SpawnLocationOutOffset);

        // A throw at this angle passes d ahead and h up at the speed v with v² = g·d² / (2·cos²·(d·tan - h)).
        double level = far - (cosine * ability.SpawnLocationOutOffset);
        double gravity = -ArcHoverTuning.GravityZ * ability.GravityScale;
        double rise = (level * sine / cosine) - (target.Z - start.Z);
        if (level <= 0 || rise <= 0)
        {
            return null;
        }

        double speed = Math.Sqrt(gravity * level * level / (2 * cosine * cosine * rise));
        if (!(speed > 0) || speed > ability.MuzzleSpeed)
        {
            return null;
        }

        Vector3D velocity = Along(default, forward, speed);
        ArcMortarShot shot = new(start, velocity, level / (cosine * speed), angle, target);
        return collision is null || Free(shot, mortar, gravity, target, collision) ? shot : null;
    }

    // Whether a shell gets to its target or comes down near enough.
    private static bool Free(ArcMortarShot shot, ArcMortar mortar, double gravity, Vector3D target, CollisionWorld collision) =>
        Hits(shot, mortar, gravity, collision) is not { } ball || (ball.Z - target.Z < NearHeight && Level(ball, target) < NearDistance);

    // Where a shell hits something before it gets to its target, looked at in straight pieces; null when nothing is in its way.
    private static Vector3D? Hits(ArcMortarShot shot, ArcMortar mortar, double gravity, CollisionWorld collision)
    {
        Vector3D from = shot.Muzzle;
        for (int piece = 1; piece <= mortar.Traces; piece++)
        {
            double at = shot.Seconds * piece / mortar.Traces;
            Vector3D to = Along(Along(shot.Muzzle, shot.Velocity, at), new Vector3D(0, 0, -1), gravity * at * at / 2);
            if (collision.SweepSphere(from, to, mortar.ShellRadius, CollisionChannel.WorldStatic, CollisionComplexity.Simple) is { } hit)
            {
                return Along(from, new Vector3D(to.X - from.X, to.Y - from.Y, to.Z - from.Z), hit.Distance / Math.Max(ArcRoutes.Distance(from, to), 1e-6));
            }

            from = to;
        }

        return null;
    }

    private static Vector3D Along(Vector3D from, Vector3D way, double by) => new(from.X + (way.X * by), from.Y + (way.Y * by), from.Z + (way.Z * by));

    private static double Level(Vector3D from, Vector3D to) => Math.Sqrt(((to.X - from.X) * (to.X - from.X)) + ((to.Y - from.Y) * (to.Y - from.Y)));
}
