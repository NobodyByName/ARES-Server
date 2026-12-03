namespace Ares.Raid.World.Players;

/// <summary>The healing the raid's players got: one log line per completed healing item use and per heal or repair over time that ended.</summary>
public sealed class PlayerHealingLog
{
    /// <summary>Name of the log line of each healing event.</summary>
    public const string EventName = "raid_player_heal";

    private readonly List<string> _events = [];

    /// <summary>The raid's player healing events, oldest first.</summary>
    public IReadOnlyList<string> Events => _events;

    internal void Add(string entry) => _events.Add(entry);
}
