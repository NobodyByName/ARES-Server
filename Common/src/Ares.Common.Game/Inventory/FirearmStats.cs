using Ares.Structs.Game.Inventory;

namespace Ares.Common.Game.Inventory;

/// <summary>
/// The values a firearm fires and reloads with: its class's authored values at quality 0 with its installed mods'
/// modifiers applied. Each stat adds the mods' additions to the authored value, then multiplies by their ratios; the
/// client rounds the magazine size up.
/// </summary>
/// <param name="Firearm">The firearm class's authored values.</param>
/// <param name="ClipSize">Rounds the magazine holds.</param>
/// <param name="FireRate">Shots per minute.</param>
/// <param name="ReloadSeconds">The full reload time, in seconds.</param>
public sealed record FirearmStats(FirearmDefinition Firearm, int ClipSize, double FireRate, double ReloadSeconds)
{
    /// <summary>The values of a firearm with the given mods installed.</summary>
    /// <param name="firearm">The firearm class's authored values.</param>
    /// <param name="mods">The installed mods; none for a bare firearm.</param>
    /// <returns>The firearm's values.</returns>
    public static FirearmStats Of(FirearmDefinition firearm, IReadOnlyCollection<WeaponModDefinition> mods)
    {
        ArgumentNullException.ThrowIfNull(firearm);
        ArgumentNullException.ThrowIfNull(mods);
        double reload = firearm.BaseReloadSeconds + (firearm.ReloadModifierSeconds.Count > 0 ? firearm.ReloadModifierSeconds[0] : 0);
        return new FirearmStats(firearm,
            checked((int)Math.Ceiling(Apply(firearm.ClipSize, mods.Select(mod => mod.ClipSize)))),
            Apply(firearm.FireRate, mods.Select(mod => mod.FireRate)),
            Apply(reload, mods.Select(mod => mod.ReloadTime)));
    }

    private static double Apply(double value, IEnumerable<WeaponStatModifier> modifiers)
    {
        double added = value, ratio = 1;
        foreach (WeaponStatModifier modifier in modifiers)
        {
            added += modifier.Add;
            ratio *= Ratio(modifier.AddMultiply) * Ratio(modifier.Multiply);
        }

        return added * ratio;

        // A cooked modifier leaves an unset ratio at 0.
        static double Ratio(double value) => value == 0 ? 1 : value;
    }
}
