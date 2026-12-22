namespace Ares.Structs.Game.Inventory;

/// <summary>What a weapon mod item class (a Blueprint deriving from <c>UWeaponModItem</c>) changes about the weapon it is on.</summary>
/// <param name="ItemClass">Class path of the mod item, as <see cref="ItemDefinition.ItemClass"/> names it.</param>
/// <param name="ModSlot">Asset id of the mod slot it goes in (<c>ModSlotAsset</c>), as <see cref="FirearmDefinition.ModSlots"/> names it.</param>
/// <param name="Modifiers">What it changes.</param>
public sealed record WeaponModDefinition(string ItemClass, long ModSlot, WeaponModifiers Modifiers);
