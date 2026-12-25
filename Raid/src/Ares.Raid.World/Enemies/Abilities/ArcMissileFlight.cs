using Ares.Common.GameData;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>How something an ARC fired ended.</summary>
public enum MissileEnding
{
    /// <summary>It was gone at its range.</summary>
    Gone,

    /// <summary>It exploded.</summary>
    Exploded,

    /// <summary>It burst into grenades.</summary>
    Burst,
}

/// <summary>The end of something an ARC fired.</summary>
/// <param name="Seconds">Seconds after it was fired.</param>
/// <param name="Point">Where, in world centimetres.</param>
/// <param name="Normal">The normal of what it hit (unit), away from it; none when it hit nothing.</param>
/// <param name="Ending">How.</param>
public readonly record struct MissileEnd(double Seconds, Vector3D Point, Vector3D Normal, MissileEnding Ending);

/// <summary>How something an ARC fired moves, from where it was fired to its end.</summary>
public interface IArcMissileFlight
{
    /// <summary>Where it is, in world centimetres.</summary>
    Vector3D Location { get; }

    /// <summary>Its velocity, in centimetres per second.</summary>
    Vector3D Velocity { get; }

    /// <summary>Moves it on.</summary>
    /// <param name="seconds">Seconds since it was fired.</param>
    /// <param name="players">The players, where they stand now.</param>
    /// <returns>Its end, else null.</returns>
    MissileEnd? Advance(double seconds, IReadOnlyList<ArcSensedPlayer> players);
}

/// <summary>
/// The flight of a missile or a shell: a bullet's, to the player it enters or to where it hits the world. A shell that
/// bursts (<see cref="ArcScatter"/>) does so there at the latest, and before that once it is near where it was fired at.
/// </summary>
/// <param name="flight">The bullet's flight.</param>
/// <param name="scatter">How it bursts; null for one that explodes where it hits.</param>
/// <param name="target">Where it was fired at, in world centimetres.</param>
internal sealed class ArcMissileFlight(ArcBulletFlight flight, ArcScatter? scatter = null, Vector3D target = default) : IArcMissileFlight
{
    private bool _shot;

    /// <inheritdoc />
    public Vector3D Location => flight.Location;

    /// <inheritdoc />
    public Vector3D Velocity => flight.Velocity;

    private MissileEnding AtHit => scatter is null ? MissileEnding.Exploded : MissileEnding.Burst;

    /// <summary>Someone shot it: it explodes where it is.</summary>
    public void Shoot() => _shot = true;

    /// <inheritdoc />
    public MissileEnd? Advance(double seconds, IReadOnlyList<ArcSensedPlayer> players)
    {
        if (_shot)
        {
            return new MissileEnd(seconds, flight.Location, ArcHoverMath.Up.ToVector3D(), MissileEnding.Exploded);
        }

        if (flight.Advance(seconds, players) is { } met)
        {
            return new MissileEnd(met.Seconds, met.Entry.Point, met.Entry.Normal, AtHit);
        }

        if (!flight.Ended)
        {
            return scatter is not null && seconds >= scatter.MinSeconds && (seconds >= scatter.MaxSeconds || ArcRoutes.Distance(flight.Location, target) <= scatter.Distance)
                ? new MissileEnd(seconds, flight.Location, default, MissileEnding.Burst)
                : null;
        }

        return flight.Impact is { } impact && flight.Seconds >= impact.Seconds
            ? new MissileEnd(impact.Seconds, impact.Point, new Vector3D(impact.Normal.X, impact.Normal.Y, impact.Normal.Z), AtHit)
            : new MissileEnd(flight.Seconds, flight.Location, default, MissileEnding.Gone);
    }
}
