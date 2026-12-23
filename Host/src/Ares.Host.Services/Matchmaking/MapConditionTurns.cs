using Ares.Structs.Backend.Matchmaking;
using Ares.Structs.Game.World;

namespace Ares.Host.Services.Matchmaking;

/// <summary>
/// The map conditions a scenario goes through, one after the other. The turns follow the clock alone, counted from the Unix
/// epoch, so they are the same after a restart. A single condition is always in force.
/// </summary>
/// <param name="conditions">The conditions in order, at least one; null for a turn without one. After the last, the first comes again.</param>
/// <param name="turn">How long each lasts, in whole seconds.</param>
public sealed class MapConditionTurns(IReadOnlyList<RoundConfiguration?> conditions, TimeSpan turn)
{
    // The client moves from one condition to the next by itself, and asks for the list again now and then.
    private static readonly TimeSpan s_announced = TimeSpan.FromDays(1);

    private readonly long _turnSeconds = (long)turn.TotalSeconds;

    /// <summary>The conditions that take turns, each once.</summary>
    public IEnumerable<RoundConfiguration> Conditions => conditions.OfType<RoundConfiguration>().DistinctBy(condition => condition.Key);

    /// <summary>The condition in force at a time.</summary>
    /// <param name="now">The time.</param>
    /// <returns>The condition, or null during a turn without one.</returns>
    public RoundConfiguration? At(DateTimeOffset now) => Of(now.ToUnixTimeSeconds() / _turnSeconds);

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
        long last = (now + s_announced).ToUnixTimeSeconds() / _turnSeconds;
        for (long index = now.ToUnixTimeSeconds() / _turnSeconds; index <= last; index++)
        {
            if (Of(index) is { } condition)
            {
                announced.Add(new MapConditionSetting(condition.Key, index * _turnSeconds, _turnSeconds, condition.AssetId));
            }
        }

        return announced;
    }

    private RoundConfiguration? Of(long index) => conditions[(int)(index % conditions.Count)];
}
