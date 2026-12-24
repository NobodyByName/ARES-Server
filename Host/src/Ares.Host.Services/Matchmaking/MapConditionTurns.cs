using Ares.Common.Game.Raids;
using Ares.Structs.Backend.Matchmaking;
using Ares.Structs.Game.World;

namespace Ares.Host.Services.Matchmaking;

/// <summary>The map conditions a scenario goes through, one after the other. A single condition is always in force.</summary>
/// <param name="conditions">The conditions in order, at least one; null for a turn without one. After the last, the first comes again.</param>
/// <param name="clock">When each is in force.</param>
public sealed class MapConditionTurns(IReadOnlyList<RoundConfiguration?> conditions, MapConditionClock clock)
{
    // The client moves from one condition to the next by itself, and asks for the list again now and then.
    private static readonly TimeSpan s_announced = TimeSpan.FromDays(1);

    /// <summary>The conditions that take turns, each once.</summary>
    public IEnumerable<RoundConfiguration> Conditions => conditions.OfType<RoundConfiguration>().DistinctBy(condition => condition.Key);

    /// <summary>The condition in force at a time.</summary>
    /// <param name="now">The time.</param>
    /// <returns>The condition, or null during a turn without one.</returns>
    public RoundConfiguration? At(DateTimeOffset now) => Of(clock.TurnAt(now));

    /// <summary>The condition in force and those of the next day, as the client gets them.</summary>
    /// <param name="now">The time.</param>
    /// <returns>The conditions with their times, in order.</returns>
    public IReadOnlyList<MapConditionSetting> Announced(DateTimeOffset now)
    {
        if (conditions is [{ } always])
        {
            return [new MapConditionSetting(always.Key, 0, 0, always.AssetId)];
        }

        List<MapConditionSetting> announced = [];
        long last = clock.TurnAt(now + s_announced);
        for (long turn = clock.TurnAt(now); turn <= last; turn++)
        {
            if (Of(turn) is { } condition)
            {
                announced.Add(new MapConditionSetting(condition.Key, clock.StartOf(turn), clock.TurnSeconds, condition.AssetId));
            }
        }

        return announced;
    }

    private RoundConfiguration? Of(long turn) => conditions[clock.EntryOf(turn, conditions.Count)];
}
