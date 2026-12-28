using System.Collections.Immutable;

namespace Ares.Structs.Game.Effects;

/// <summary>Decoded <c>NiagaraSettings</c> subset from <c>next-batch-effects-dataassets-17.json</c>.</summary>
public sealed record EffectsDataAssetsBatch17NiagaraSettings(
    string? DefaultNiagaraSystemPath);

/// <summary>Decoded <c>AudioSettings</c> subset from <c>next-batch-effects-dataassets-17.json</c>.</summary>
public sealed record EffectsDataAssetsBatch17AudioSettings(
    string? DefaultSoundPath,
    double? NormalOffset,
    double? FadeOutTime);

/// <summary>Cooked effect data asset entry from <c>next-batch-effects-dataassets-17.json</c>. Absent setting groups remain <see langword="null"/>.</summary>
public sealed record EffectsDataAssetsBatch17Entry(
    string Name,
    string DataAssetPath,
    string Category,
    EffectsDataAssetsBatch17NiagaraSettings? NiagaraSettings,
    EffectsDataAssetsBatch17AudioSettings? AudioSettings,
    string? DecalSettings,
    string? CameraShakeSettings,
    string? ForceFeedbackSettings);

/// <summary>
/// Verified catalog of all 25 cooked assets (25 complete <c>ScriptImport:8161d736ce20790</c> exports)
/// in <c>next-batch-effects-dataassets-17.json</c> from <c>/Game/Pioneer/Effects/DataAssets/Items/</c>
/// (20 <c>DA_Grab_*</c>, 4 <c>DA_Pickup*</c>, 1 <c>DA_ShieldChargerSmall_Complete</c>; 22 remaining).
/// Absent setting groups and absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public static class EffectsDataAssetsBatch17Catalog
{
    /// <summary>All 25 item effect data asset entries in batch 17.</summary>
    public static ImmutableArray<EffectsDataAssetsBatch17Entry> Entries { get; } =
    [
        new("DA_Grab_PlasticCables", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_PlasticCables", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_PlasticCables.Grab_PlasticCables", null, 1d), null, null, null),
        new("DA_Grab_PlasticJar", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_PlasticJar", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_PlasticJar.Grab_PlasticJar", null, 1d), null, null, null),
        new("DA_Grab_PlasticMetalCablesSmall", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_PlasticMetalCablesSmall", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_PlasticMetalCablesSmall.Grab_PlasticMetalCablesSmall", null, 1d), null, null, null),
        new("DA_Grab_PlasticParts", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_PlasticParts", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_PlasticParts.Grab_PlasticParts", null, 1d), null, null, null),
        new("DA_Grab_Plastics", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Plastics", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_PlasticTrash.Grab_PlasticTrash", null, 1d), null, null, null),
        new("DA_Grab_RockSalt", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_RockSalt", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_RockSalt.Grab_RockSalt", null, 1d), null, null, null),
        new("DA_Grab_Rope", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Rope", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Rope.Grab_Rope", null, null), null, null, null),
        new("DA_Grab_RubberDuck", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_RubberDuck", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_RubberDuck.Grab_RubberDuck", null, 1d), null, null, null),
        new("DA_Grab_Shaker", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Shaker", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Shaker.Grab_Shaker", null, 1d), null, null, null),
        new("DA_Grab_Silencer_Shotgun", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Silencer_Shotgun", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Silencer_Shotgun.Grab_Silencer_Shotgun", null, null), null, null, null),
        new("DA_Grab_SteelWire", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_SteelWire", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_SteelWire.Grab_SteelWire", null, 1d), null, null, null),
        new("DA_Grab_SteeringWheel", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_SteeringWheel", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_SteeringWheel.Grab_SteeringWheel", null, null), null, null, null),
        new("DA_Grab_TeslaCoil", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_TeslaCoil", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_TeslaCoil.Grab_TeslaCoil", null, null), null, null, null),
        new("DA_Grab_TimedBomb", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_TimedBomb", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_TimedBomb.Grab_TimedBomb", null, null), null, null, null),
        new("DA_Grab_Toolbox", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Toolbox", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_ToolBox.Grab_ToolBox", null, null), null, null, null),
        new("DA_Grab_VitaShotsBox", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_VitaShotsBox", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_VitaShotsBox.Grab_VitaShotsBox", null, null), null, null, null),
        new("DA_Grab_WeaponTechMod", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_WeaponTechMod", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_WeaponTechMod.Grab_WeaponTechMod", null, null), null, null, null),
        new("DA_Grab_WhiteFlag", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_WhiteFlag", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_WhiteFlag.Grab_WhiteFlag", null, null), null, null, null),
        new("DA_Grab_WolfPack", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_WolfPack", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_WolfPack.Grab_WolfPack", null, null), null, null, null),
        new("DA_Grab_ZipLine", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_ZipLine", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_ZipLine.Grab_ZipLine", null, null), null, null, null),
        new("DA_PickupAmmo", "/Game/Pioneer/Effects/DataAssets/Items/DA_PickupAmmo", "Items", null, new("/Game/Pioneer/Audio/Inventory/Inventory_GenericItemPickup.Inventory_GenericItemPickup", null, null), null, null, null),
        new("DA_PickupLauncher", "/Game/Pioneer/Effects/DataAssets/Items/DA_PickupLauncher", "Items", null, new("/Game/Pioneer/Audio/Inventory/Inventory_PickUpLauncher.Inventory_PickUpLauncher", null, null), null, null, null),
        new("DA_PickupWeapon_LMG", "/Game/Pioneer/Effects/DataAssets/Items/DA_PickupWeapon_LMG", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Weapon_LMG.Grab_Weapon_LMG", null, null), null, null, null),
        new("DA_PickupWeapon_SMG", "/Game/Pioneer/Effects/DataAssets/Items/DA_PickupWeapon_SMG", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Weapon_SMG.Grab_Weapon_SMG", null, null), null, null, null),
        new("DA_ShieldChargerSmall_Complete", "/Game/Pioneer/Effects/DataAssets/Items/DA_ShieldChargerSmall_Complete", "Items", new("/Game/Pioneer/Effects/Systems/Items/NS_Armor_Recharge_Small.NS_Armor_Recharge_Small"), new("/Game/Pioneer/Audio/Gadgets/ShieldCharger/ShieldChargerSmall_Complete.ShieldChargerSmall_Complete", null, 4d), null, null, null),
    ];
}
