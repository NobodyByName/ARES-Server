using Ares.Raid.World.Collision;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// Whether an ARC is stuck, as the game tells it: it looks at where it is five times a second, and is stuck once it has been
/// near the middle of the last fifty of those places for long enough, although it wants to go somewhere.
/// </summary>
/// <param name="distance">How near, in centimetres.</param>
/// <param name="seconds">How long, in seconds.</param>
internal sealed class ArcStuck(double distance, double seconds)
{
    private const double Interval = 0.2;
    private const int Places = 50;
    private const int LeastPlaces = 20;

    private readonly Queue<Double3> _places = new(Places);
    private Double3 _sum;
    private double _next = double.NegativeInfinity;
    private double? _since;

    /// <summary>Looks at where it is.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="at">Its middle, in world centimetres.</param>
    /// <param name="wants">Whether it wants to be somewhere else.</param>
    /// <param name="legs">The share of its legs it still has, from 0 to 1; 1 for one that flies.</param>
    /// <returns>Whether it is stuck; it then starts looking anew.</returns>
    public bool Update(double now, Double3 at, bool wants, double legs = 1)
    {
        if (!wants || legs <= 0)
        {
            Clear();
            return false;
        }

        if (now < _next)
        {
            return false;
        }

        _next = now + Interval;
        if (_places.Count == Places)
        {
            _sum -= _places.Dequeue();
        }

        _places.Enqueue(at);
        _sum += at;
        if (_places.Count < LeastPlaces || (at - (_sum * (1.0 / _places.Count))).Length() >= distance * legs)
        {
            _since = null;
            return false;
        }

        _since ??= now;
        if (now - _since < seconds)
        {
            return false;
        }

        Clear();
        return true;
    }

    private void Clear()
    {
        _places.Clear();
        (_sum, _since, _next) = (default, null, double.NegativeInfinity);
    }
}
