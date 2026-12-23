using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>An extraction point's shutdown.</summary>
/// <param name="Point">The extraction point.</param>
/// <param name="TimeLeft">Seconds left in the raid, as players see them, at which it shuts down.</param>
public sealed record ExtractionPointShutdown(ExtractionPoint Point, double TimeLeft)
{
    /// <summary>Seconds left in the raid, as players see them, at which players are warned of it.</summary>
    public double WarnedAt => TimeLeft + ExtractionShutdowns.WarningSeconds;
}

/// <summary>
/// When a raid's extraction points shut down, one after the other in an order drawn for the raid: the first at the round's
/// first shutdown time, the last when the time players see reaches zero, the others evenly in between. One that is shut
/// down can no longer be called; one that was called before still comes and leaves (<see cref="ExtractionStates.ShutDown"/>).
/// The MultiProbe points take no part in that order: they all stay open until the time players see reaches zero, and a
/// capsule called before that leaves before the raid ends (<see cref="MultiProbeStates.ShutDown"/>). That is guesses 11 and
/// 15 (docs/content-files/extraction-capsules.md).
/// </summary>
public sealed class ExtractionPointShutdowns
{
    // Keeps the order apart from the raid's other draws from its seed.
    private const int OrderSalt = 0x5D07;

    private readonly ExtractionStates _states;
    private readonly MultiProbeStates? _probes;
    private readonly double _gracePeriod;
    private double? _overAt;

    /// <summary>Draws the order and sets the times.</summary>
    /// <param name="points">The raid's extraction points.</param>
    /// <param name="states">Their states.</param>
    /// <param name="timer">The raid's session timer.</param>
    /// <param name="firstShutdown">Seconds into the raid the first one shuts down.</param>
    /// <param name="seed">The raid's seed.</param>
    /// <param name="probes">The raid's MultiProbe points, or null for none.</param>
    public ExtractionPointShutdowns(IReadOnlyList<ExtractionPoint> points, ExtractionStates states, RaidTimer timer, double firstShutdown, int seed,
        MultiProbeStates? probes = null)
    {
        ArgumentNullException.ThrowIfNull(points);
        ArgumentNullException.ThrowIfNull(timer);
        _states = states ?? throw new ArgumentNullException(nameof(states));
        _probes = probes is { Count: > 0 } ? probes : null;
        _gracePeriod = timer.GracePeriod;
        ExtractionPoint[] order = [.. points];
        new Random(seed ^ OrderSalt).Shuffle(order);

        // The last extraction point of the list shuts down first.
        double afterFirst = Math.Max(timer.Length - timer.GracePeriod - Math.Max(firstShutdown, 0), 0);
        All = [.. order.Select((point, index) => new ExtractionPointShutdown(point, index == order.Length - 1 ? afterFirst : afterFirst * index / (order.Length - 1)))];
    }

    /// <summary>Every extraction point's shutdown, from the last one to the first one, without the MultiProbe points.</summary>
    public IReadOnlyList<ExtractionPointShutdown> All { get; }

    /// <summary>Whether every extraction point is shut down and gone, which ends the raid: false in a raid without any.</summary>
    public bool Over => (All.Count != 0 || _probes is not null) && _probes?.Over != false
        && All.All(shutdown => _states.Get(shutdown.Point.Index).State == ExtractionState.Disabled);

    /// <summary>Shuts down the extraction points whose time has come. One that is shut down stays so, even if the raid's timer moves back.</summary>
    /// <param name="timeLeft">Seconds left in the raid, as players see them.</param>
    /// <param name="at">Server world time, in seconds.</param>
    public void Advance(double timeLeft, double at)
    {
        foreach (ExtractionPointShutdown shutdown in All)
        {
            if (timeLeft <= shutdown.TimeLeft)
            {
                _states.ShutDown(shutdown.Point.Index, at);
            }
        }

        if (_probes is not null && timeLeft <= 0)
        {
            _probes.ShutDown(at, at + timeLeft + _gracePeriod);
        }

        if (Over)
        {
            _overAt ??= at;
        }
    }

    /// <summary>Seconds since every extraction point was shut down and gone, or null while one is not (see <see cref="Over"/>).</summary>
    /// <param name="at">Server world time, in seconds.</param>
    /// <returns>The seconds, counted from the first <see cref="Advance"/> that found them gone.</returns>
    public double? OverFor(double at) => at - _overAt;

    /// <summary>The shutdown players have to be warned of as the time left passes its warning: the latest one if it passed several.</summary>
    /// <param name="from">Seconds left as players saw them before.</param>
    /// <param name="to">Seconds left as they see them now.</param>
    /// <returns>The shutdown, or null when there is none to warn of. One that already happened needs no warning.</returns>
    public ExtractionPointShutdown? Warning(double from, double to) => All.FirstOrDefault(shutdown =>
        shutdown.WarnedAt < from && shutdown.WarnedAt >= to && shutdown.TimeLeft < to && _states.Get(shutdown.Point.Index).ShutAt is null);
}
