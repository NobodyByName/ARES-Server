namespace Ares.Common.Game.Enemies;

/// <summary>Works out whether an ARC can still use a capability, without keeping any state.</summary>
public static class ArcCapabilityRules
{
    /// <summary>
    /// Whether enough of a capability's parts are unbroken for it to work: the share of them it asks for, rounded down, and at
    /// least one. Damage that leaves a part whole does not matter.
    /// </summary>
    /// <param name="partIds">The parts it is made of.</param>
    /// <param name="share">The share of them it needs (<c>RequiredIntactnessUNorm</c>).</param>
    /// <param name="health">The current health of every part of the ARC, by part id.</param>
    /// <returns>True when it can start and go on.</returns>
    public static bool Works(IReadOnlyList<int> partIds, double share, IReadOnlyList<double> health)
    {
        ArgumentNullException.ThrowIfNull(partIds);
        ArgumentNullException.ThrowIfNull(health);
        return partIds.Count(part => health[part] > 0) >= Math.Max(Math.Floor(partIds.Count * share), 1);
    }
}
