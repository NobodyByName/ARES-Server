using Ares.Structs.Net.GameplayTags;

namespace Ares.Structs.Game.Characters;

/// <summary>
/// Gameplay tags the damage calls send by network index (<see cref="GameplayTagNetIndex"/>), and the
/// width of that index. Both belong to the current game build.
/// </summary>
public static class DamageTags
{
    /// <summary>Bits of a gameplay tag's network index: enough for every tag the game registers.</summary>
    public const int NetIndexBits = 15;

    /// <summary>
    /// The tag of a Wasp bullet hit on a player: the hit reaction's damage type tag and the executed gameplay cue's tag
    /// (its name is not known).
    /// </summary>
    public const ushort UnknownWaspBulletHit = 5043;

    /// <summary>
    /// The tag of one heal of a heal over time on the healed player: its hit reaction's damage type tag (its name is not
    /// known).
    /// </summary>
    public const ushort UnknownHealOverTimeHeal = 5049;
}
