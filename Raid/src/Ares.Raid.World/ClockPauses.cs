using System.Globalization;

namespace Ares.Raid.World;

/// <summary>
/// The time a raid's clock missed. It stands still while the machine sleeps or its virtual machine is paused, but the clients play
/// on, and what they did meanwhile must not count as too fast. A wall clock that goes on tells how long that was; one that is set
/// back tells nothing, and one that is set forward looks like a pause.
/// </summary>
/// <param name="wallClock">The time of day, in seconds from any moment.</param>
public sealed class ClockPauses(Func<double> wallClock)
{
    /// <summary>The longest time one pause counts for, in seconds. ARES's own choice, for a wall clock that is set forward by much more.</summary>
    public const double MostSeconds = 60;

    // Below this the clocks merely differ a little.
    private const double LeastSeconds = 1;

    private (double Clock, double Wall)? _last;

    /// <summary>All the time missed so far, in seconds.</summary>
    public double Missed { get; private set; }

    /// <summary>The pauses, for the log.</summary>
    public EventLog<string> Events { get; } = [];

    /// <summary>Compares the clocks; once per server tick.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    internal void Advance(double now)
    {
        double wall = wallClock();
        if (_last is { } last && wall - last.Wall - (now - last.Clock) is > LeastSeconds and var pause)
        {
            double missed = Math.Min(pause, MostSeconds);
            Missed += missed;
            Events.Add(string.Create(CultureInfo.InvariantCulture, $"stood still for {pause:F1} s, players get {missed:F1} s of input for it"));
        }

        _last = (now, wall);
    }
}
