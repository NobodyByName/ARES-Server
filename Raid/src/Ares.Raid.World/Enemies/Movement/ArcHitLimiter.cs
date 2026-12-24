using Ares.Common.Game.Enemies;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// Keeps rapid fire from piling pushes up on an ARC: of the hits of each force class, only so many push it within a second
/// (<see cref="ArcPhysicsProfile.HitsPerSecond"/>). Each class counts on its own, whoever fired.
/// </summary>
internal sealed class ArcHitLimiter
{
    // How long a push counts against its class's limit (seconds).
    private const double CountedSeconds = 1;

    private readonly Dictionary<ForceMagnitude, Queue<double>> _pushes = [];

    /// <summary>Counts a hit when it may push the ARC.</summary>
    /// <param name="magnitude">The hit's force class.</param>
    /// <param name="limits">How many hits of each class push it within a second; a class not listed has no limit.</param>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <returns>False when as many hits of the class pushed it within the last second already.</returns>
    public bool Take(ForceMagnitude magnitude, IReadOnlyDictionary<ForceMagnitude, int> limits, double now)
    {
        if (!limits.TryGetValue(magnitude, out int limit))
        {
            return true;
        }

        if (!_pushes.TryGetValue(magnitude, out Queue<double>? pushes))
        {
            _pushes[magnitude] = pushes = new Queue<double>();
        }

        while (pushes.TryPeek(out double pushed) && now - pushed >= CountedSeconds)
        {
            pushes.Dequeue();
        }

        if (pushes.Count >= limit)
        {
            return false;
        }

        pushes.Enqueue(now);
        return true;
    }
}
