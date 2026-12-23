using System.Diagnostics;
using System.Text.Json.Nodes;

namespace Ares.Raid;

/// <summary>
/// Time spent in one part of the socket loop over a summary interval: runs, average and worst in milliseconds, and how
/// many runs took longer than one 30 Hz frame.
/// </summary>
internal sealed class LoopTimes
{
    private const double SlowSeconds = 1.0 / 30;

    private int _runs;
    private double _totalSeconds;
    private double _maxSeconds;
    private int _slow;

    /// <summary>Adds a run.</summary>
    /// <param name="started">The timestamp it started at.</param>
    public void Add(long started)
    {
        double seconds = Stopwatch.GetElapsedTime(started).TotalSeconds;
        _runs++;
        _totalSeconds += seconds;
        _maxSeconds = Math.Max(_maxSeconds, seconds);
        _slow += seconds > SlowSeconds ? 1 : 0;
    }

    /// <summary>The times since the last call, for the log.</summary>
    public JsonObject Take()
    {
        JsonObject summary = new()
        {
            ["runs"] = _runs,
            ["total"] = Math.Round(_totalSeconds * 1000, 1),
            ["average"] = _runs == 0 ? 0 : Math.Round(_totalSeconds * 1000 / _runs, 3),
            ["max"] = Math.Round(_maxSeconds * 1000, 3),
            ["slow"] = _slow,
        };
        (_runs, _totalSeconds, _maxSeconds, _slow) = (0, 0, 0, 0);
        return summary;
    }
}
