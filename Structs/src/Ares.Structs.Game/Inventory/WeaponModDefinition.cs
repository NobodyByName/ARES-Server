namespace Ares.Structs.Game.Inventory;

/// <summary>
/// One weapon stat's modifier (<c>FWeaponStatModifier</c>, one member per <c>EWeaponStatModifierOp</c>). A mod's baked
/// delta is its change to the default modifier: <paramref name="Add"/> is added to the stat, and each ratio multiplies
/// it, 0 standing for no ratio (a cooked block leaves out members at their zero default).
/// </summary>
/// <param name="Add">Added to the stat (<c>Add</c>), for example the rounds an extended magazine adds.</param>
/// <param name="AddMultiply">Ratio the stat is multiplied by (<c>AddMultiply</c>), for example 1.15; 0 for none.</param>
/// <param name="Multiply">A second ratio the stat is multiplied by (<c>Multiply</c>); 0 for none.</param>
public readonly record struct WeaponStatModifier(double Add, double AddMultiply, double Multiply)
{
    /// <summary>A modifier that changes nothing.</summary>
    public static WeaponStatModifier None => default;
}

/// <summary>
/// The stat modifiers of a weapon mod item class (a Blueprint deriving from <c>UWeaponModItem</c>) for the stats the raid
/// server simulates, from its baked modifiers delta (<c>ModData.BakedModifiersDelta</c>). Recoil, dispersion, zoom,
/// equip and projectile modifiers are the client's own simulation and are not kept; no mod of the supported build
/// changes physical damage.
/// </summary>
/// <param name="ItemClass">Class path of the mod item, as <see cref="ItemDefinition.ItemClass"/> names it.</param>
/// <param name="ClipSize">Modifier of the rounds the magazine holds (<c>ClipSize</c>).</param>
/// <param name="FireRate">Modifier of the shots per minute (<c>FireRate</c>).</param>
/// <param name="ReloadTime">Modifier of the reload time (<c>ReloadTime</c>).</param>
public sealed record WeaponModDefinition(
    string ItemClass,
    WeaponStatModifier ClipSize,
    WeaponStatModifier FireRate,
    WeaponStatModifier ReloadTime);
