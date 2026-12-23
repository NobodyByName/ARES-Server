using Ares.Structs.Game.Loot;

namespace Ares.Common.Game.Loot;

/// <summary>Where the items of a breach go.</summary>
public enum BreachItemPlacement
{
    /// <summary>On the ground in front of the raider.</summary>
    Ground,

    /// <summary>Into the raider's backpack; what does not fit goes on the ground.</summary>
    Backpack,
}

/// <summary>How a breach gives a raider with the skill for it items; the game data lists which items (<see cref="BreachItemList"/>).</summary>
/// <param name="Draws">How many stacks a breach draws.</param>
/// <param name="Placement">Where they go.</param>
public sealed record BreachItemSettings(LootRange Draws, BreachItemPlacement Placement)
{
    /// <summary>Most stacks one breach draws.</summary>
    public const int MaxDraws = 10;
}
