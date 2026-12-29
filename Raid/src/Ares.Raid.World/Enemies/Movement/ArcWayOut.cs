using Ares.Raid.World.Collision;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// The way an engaged ARC (<see cref="ArcEngagedFlight"/>) backs out of a tight spot. Pressed against something it would push
/// on toward its goal and stay there, and in air too narrow for its pathing it may find no way. It first flies to an open
/// spot near it that its body reaches without touching anything, the one that takes it least out of its way, and goes on
/// from there. A spot it does not reach in time is given up for another one.
/// </summary>
internal sealed class ArcWayOut
{
    // Pressed against something in place for this long (seconds), it backs out.
    private const double PressedSeconds = 1;

    // How often (seconds) it checks whether it is in a tight spot, and how long it tries to reach a spot.
    private const double CheckSeconds = 0.25;
    private const double TrySeconds = 3;

    // It has reached a spot this close to it (cm), or half the way there for a spot nearer than twice that.
    private const double ReachedDistance = 60;

    // How far away it looks for spots, in shares of its body radius.
    private static readonly double[] s_reaches = [0.5, 1, 1.75, 2.5];

    // A spot it gave up keeps others this close to it (cm) from being tried next.
    private const double GivenUpDistance = 100;

    private static readonly Double3[] s_ways = Ways();

    private readonly ArcFlightSafety _safety;
    private readonly double _radius;
    private Double3? _spot;
    private Double3? _givenUp;
    private double _reached;
    private double _until;
    private double _checkAt = double.NegativeInfinity;

    /// <summary>The way out for an ARC.</summary>
    /// <param name="safety">What keeps it clear of the world.</param>
    /// <param name="radius">Its body's radius, in centimetres.</param>
    public ArcWayOut(ArcFlightSafety safety, double radius) => (_safety, _radius) = (safety, radius);

    /// <summary>The spot it backs out to now, or null while it flies on to its goal.</summary>
    /// <param name="location">Where it is, in world centimetres.</param>
    /// <param name="goal">Where it flies to.</param>
    /// <param name="lost">Whether its pathing found no way there.</param>
    /// <param name="stuckSeconds">How long it has been pressed against something in place (<see cref="ArcHitFlight.StuckSeconds"/>).</param>
    /// <param name="clock">Raid clock, in seconds.</param>
    public Double3? Toward(Double3 location, Double3 goal, bool lost, double stuckSeconds, double clock)
    {
        if (_spot is { } spot)
        {
            if ((spot - location).Length() > _reached && clock < _until)
            {
                return spot;
            }

            _givenUp = clock < _until ? null : spot;
            _spot = null;
        }

        if (clock < _checkAt)
        {
            return null;
        }

        _checkAt = clock + CheckSeconds;
        bool pressed = stuckSeconds >= PressedSeconds;
        if (!pressed && (!lost || _safety.Octree?.Locate(location).IsFree != false))
        {
            return null;
        }

        _spot = Nearest(location, goal);
        _reached = _spot is { } open ? Math.Min(ReachedDistance, (open - location).Length() / 2) : 0;
        _until = clock + TrySeconds;
        return _spot;
    }

    // The open spot its body reaches that takes it least out of its way, or null.
    private Double3? Nearest(Double3 location, Double3 goal)
    {
        Double3? best = null;
        double least = double.PositiveInfinity;
        foreach (Double3 way in s_ways)
        {
            foreach (double reach in s_reaches)
            {
                Double3 spot = location + (way * (reach * _radius));
                double length = (reach * _radius) + (goal - spot).Length();
                if (length >= least || (_givenUp is { } tried && (tried - spot).Length() < GivenUpDistance) || !_safety.IsSpot(spot))
                {
                    continue;
                }

                if (_safety.Reaches(location, spot))
                {
                    (best, least) = (spot, length);
                }
            }
        }

        return best;
    }

    // Evenly spread ways: level, up and down at 45 degrees every 45 degrees around, straight up and straight down.
    private static Double3[] Ways()
    {
        List<Double3> ways = [new(0, 0, 1), new(0, 0, -1)];
        for (int turn = 0; turn < 8; turn++)
        {
            (double sin, double cos) = Math.SinCos(turn * Math.PI / 4);
            foreach (double pitch in (double[])[0, Math.PI / 4, -Math.PI / 4])
            {
                (double rise, double level) = Math.SinCos(pitch);
                ways.Add(new Double3(cos * level, sin * level, rise));
            }
        }

        return [.. ways];
    }
}
