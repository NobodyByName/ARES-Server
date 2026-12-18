namespace Ares.Structs.Game.Inventory;

/// <summary>
/// One weapon stat's modifier (<c>FWeaponStatModifier</c>): a flat addition, a multiplier carried as the final ratio
/// (<c>AddMultiply</c>, 0 for none), and a second multiplier (<c>Multiply</c>, 0 for none). A cooked block leaves out
/// members at their zero default, so an absent stat is <see cref="None"/>.
/// </summary>
/// <param name="Add">Added to the base stat before the multipliers.</param>
/// <param name="AddMultiply">The ratio the stat is multiplied by (for example 1.15 or 0.8); 0 leaves it unchanged.</param>
/// <param name="Multiply">A second ratio the stat is multiplied by; 0 leaves it unchanged.</param>
public readonly record struct WeaponStatModifier(double Add, double AddMultiply, double Multiply)
{
    /// <summary>A modifier that changes nothing.</summary>
    public static WeaponStatModifier None => new(0, 0, 0);

    /// <summary>Whether the modifier changes nothing.</summary>
    public bool IsNone => Add == 0 && AddMultiply == 0 && Multiply == 0;

    /// <summary>The multiplier the two ratios combine to (1 when neither is set).</summary>
    public double Multiplier => (AddMultiply != 0 ? AddMultiply : 1) * (Multiply != 0 ? Multiply : 1);

    /// <summary>The stat after this modifier: the base plus the addition, times the combined multiplier.</summary>
    /// <param name="baseValue">The stat before the modifier.</param>
    /// <returns>The modified stat.</returns>
    public double Apply(double baseValue) => (baseValue + Add) * Multiplier;
}

/// <summary>
/// The authored server-side stat modifiers of a weapon mod item class (a Blueprint deriving from <c>UWeaponModItem</c>),
/// read from its baked modifiers delta (<c>ModData.BakedModifiersDelta</c>). Only the stats the raid server simulates are
/// kept: the magazine size, fire rate, reload time and physical damage. Recoil, dispersion, zoom and equip modifiers are
/// the client's own presentation and change no server stat.
/// </summary>
/// <param name="ItemClass">Class path of the mod item, as <see cref="ItemDefinition.ItemClass"/> names it.</param>
/// <param name="TechnicalName">Technical name of the mod item.</param>
/// <param name="ClipSize">Modifier of the rounds the magazine holds (extended magazines add rounds).</param>
/// <param name="FireRate">Modifier of the shots per minute.</param>
/// <param name="ReloadTime">Modifier of the full reload time.</param>
/// <param name="PhysicalDamage">Modifier of one bullet's physical damage.</param>
public sealed record WeaponModDefinition(
    string ItemClass,
    string TechnicalName,
    WeaponStatModifier ClipSize,
    WeaponStatModifier FireRate,
    WeaponStatModifier ReloadTime,
    WeaponStatModifier PhysicalDamage);
