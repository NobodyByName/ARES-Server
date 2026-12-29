namespace Ares.Raid.World;

/// <summary>The copies of levels the client of the onboarding raid loads.</summary>
public sealed partial class RaidWorld
{
    /// <summary>
    /// What the client was told to load and what it made of it. Shows whether the server's names for the objects in those levels are the
    /// client's. Written on the game loop only.
    /// </summary>
    public EventLog<string> LevelCopyEvents { get; } = [];

    /// <summary>Whether this is a new player's first raid.</summary>
    internal bool IsOnboarding => GameData.Map.Onboarding is not null;
}
