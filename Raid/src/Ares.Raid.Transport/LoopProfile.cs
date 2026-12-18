using System.Diagnostics;

namespace Ares.Raid.Transport;

/// <summary>
/// Wall time the game loop spends in named parts of its work, summed until <see cref="Take"/>. A section timed inside
/// another counts in both, so a part's time is part of its parent's. One per raid process, used from the loop thread only.
/// Callers look a section up once (<see cref="Section"/>, <see cref="Sections"/>) and keep it: timing a run is then a
/// timestamp and a few field updates.
/// </summary>
public sealed class LoopProfile
{
    /// <summary>A run longer than this counts as slow: one 30 Hz frame.</summary>
    public const double SlowSeconds = 1.0 / 30;

    private static readonly long s_slowTicks = (long)(SlowSeconds * Stopwatch.Frequency);

    private readonly List<Timed> _sections = [];
    private readonly Dictionary<string, Timed> _byName = new(StringComparer.Ordinal);

    /// <summary>A section, created on first use.</summary>
    /// <param name="group">The part of the loop it belongs to (for example <c>arcs</c>).</param>
    /// <param name="name">The section within it.</param>
    /// <returns>The section, to keep and time with <see cref="Timed.Time"/>.</returns>
    public Timed Section(string group, string name)
    {
        string full = $"{group}.{name}";
        if (_byName.TryGetValue(full, out Timed? section))
        {
            return section;
        }

        section = new Timed(full);
        _byName.Add(full, section);
        _sections.Add(section);
        return section;
    }

    /// <summary>Sections of one group named after the types that run in them, each created on first use.</summary>
    /// <param name="group">The part of the loop they belong to.</param>
    /// <returns>The sections by type.</returns>
    public TypeSections Sections(string group) => new(this, group);

    /// <summary>The sections timed since the last call, busiest first, and starts over.</summary>
    /// <returns>Each section's runs and times.</returns>
    public IReadOnlyList<LoopSection> Take()
    {
        LoopSection[] sections = [.. _sections.Where(section => section.Runs > 0).Select(section => section.Take()).OrderByDescending(section => section.TotalSeconds)];
        return sections;
    }

    /// <summary>One section's running totals.</summary>
    public sealed class Timed
    {
        private long _totalTicks;
        private long _maxTicks;
        private int _slow;

        internal Timed(string name) => Name = name;

        internal int Runs { get; private set; }

        // Group and section, as group.name.
        private string Name { get; }

        /// <summary>Starts timing a run; disposing the result adds it.</summary>
        /// <returns>The running timer.</returns>
        public Timer Time() => new(this, Stopwatch.GetTimestamp());

        internal void Add(long started)
        {
            long ticks = Stopwatch.GetTimestamp() - started;
            Runs++;
            _totalTicks += ticks;
            _maxTicks = Math.Max(_maxTicks, ticks);
            _slow += ticks > s_slowTicks ? 1 : 0;
        }

        internal LoopSection Take()
        {
            double frequency = Stopwatch.Frequency;
            LoopSection section = new(Name, Runs, _totalTicks / frequency, _maxTicks / frequency, _slow);
            (Runs, _totalTicks, _maxTicks, _slow) = (0, 0, 0, 0);
            return section;
        }
    }

    /// <summary>Sections of one group by the type that runs in each.</summary>
    /// <param name="profile">The profile they belong to.</param>
    /// <param name="group">Their group.</param>
    public sealed class TypeSections(LoopProfile profile, string group)
    {
        private readonly Dictionary<Type, Timed> _byType = [];

        /// <summary>The section of a type, named after it.</summary>
        /// <param name="type">The type.</param>
        /// <returns>The section.</returns>
        public Timed For(Type type)
        {
            ArgumentNullException.ThrowIfNull(type);
            if (_byType.TryGetValue(type, out Timed? section))
            {
                return section;
            }

            section = profile.Section(group, type.Name);
            _byType.Add(type, section);
            return section;
        }
    }

    /// <summary>A running section timer.</summary>
    /// <param name="section">The section it adds to.</param>
    /// <param name="started">When it started.</param>
    public readonly struct Timer(Timed section, long started) : IDisposable
    {
        /// <summary>Adds the run.</summary>
        public void Dispose() => section.Add(started);
    }
}

/// <summary>One section's work over a summary interval.</summary>
/// <param name="Name">Group and section, as <c>group.name</c>.</param>
/// <param name="Runs">How many times it ran.</param>
/// <param name="TotalSeconds">Wall time summed over the runs.</param>
/// <param name="MaxSeconds">The longest run.</param>
/// <param name="Slow">Runs longer than <see cref="LoopProfile.SlowSeconds"/>.</param>
public sealed record LoopSection(string Name, int Runs, double TotalSeconds, double MaxSeconds, int Slow);
