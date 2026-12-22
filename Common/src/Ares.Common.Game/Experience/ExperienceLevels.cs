using System.Collections.Immutable;

namespace Ares.Common.Game.Experience;

/// <summary>The player level curve.</summary>
/// <param name="Totals">The total experience each level needs, from level 1; positive and rising.</param>
public sealed record ExperienceLevels(ImmutableArray<long> Totals)
{
    /// <summary>The level a player with <paramref name="experience"/> in total has reached: 0 before level 1.</summary>
    public int At(long experience)
    {
        int index = Totals.BinarySearch(experience);
        return index >= 0 ? index + 1 : ~index;
    }
}
