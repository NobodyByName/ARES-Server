using System.Collections.Immutable;

namespace Ares.Structs.Game.Effects;

/// <summary>Decoded <c>AudioSettings</c> subset from <c>next-batch-effects-dataassets-15.json</c>.</summary>
public sealed record EffectsDataAssetsBatch15AudioSettings(
    string? DefaultSoundPath,
    double? NormalOffset,
    double? FadeOutTime);

/// <summary>Cooked effect data asset entry from <c>next-batch-effects-dataassets-15.json</c>. Absent setting groups remain <see langword="null"/>.</summary>
public sealed record EffectsDataAssetsBatch15Entry(
    string Name,
    string DataAssetPath,
    string Category,
    string? NiagaraSettings,
    EffectsDataAssetsBatch15AudioSettings? AudioSettings,
    string? DecalSettings,
    string? CameraShakeSettings,
    string? ForceFeedbackSettings);

/// <summary>
/// Verified catalog of all 25 cooked assets (25 complete <c>ScriptImport:8161d736ce20790</c> exports)
/// in <c>next-batch-effects-dataassets-15.json</c> from <c>/Game/Pioneer/Effects/DataAssets/Items/</c> (all <c>DA_Grab_*</c> audio-only; 72 remaining).
/// Absent setting groups and unresolved import indices remain explicitly <see langword="null"/>.
/// </summary>
public static class EffectsDataAssetsBatch15Catalog
{
    /// <summary>All 25 audio-only grab effect data asset entries in batch 15.</summary>
    public static ImmutableArray<EffectsDataAssetsBatch15Entry> Entries { get; } =
    [
        new("DA_Grab_ArmourHead", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_ArmourHead", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Armor_Head.Grab_Armor_Head", null, null), null, null, null),
        new("DA_Grab_Banjo", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Banjo", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Banjo.Grab_Banjo", null, 2d), null, null, null),
        new("DA_Grab_BarrelExtender", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_BarrelExtender", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_BarrelExtender.Grab_BarrelExtender", null, null), null, null, null),
        new("DA_Grab_Battery", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Battery", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_CarBattery.Grab_CarBattery", null, null), null, null, null),
        new("DA_Grab_Binoculars", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Binoculars", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Binoculars.Grab_Binoculars", null, null), null, null, null),
        new("DA_Grab_Camera", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Camera", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Camera.Grab_Camera", null, null), null, null, null),
        new("DA_Grab_CoolingCoil", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_CoolingCoil", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_CoolingCoil.Grab_CoolingCoil", null, 1d), null, null, null),
        new("DA_Grab_DeployableMetalBox", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_DeployableMetalBox", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Deployable_MetalBox.Grab_Deployable_MetalBox", null, null), null, null, null),
        new("DA_Grab_DryLeaves", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_DryLeaves", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_DryLeaves.Grab_DryLeaves", null, null), null, null, null),
        new("DA_Grab_ElectricalParts", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_ElectricalParts", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_ElectricalParts.Grab_ElectricalParts", null, null), null, null, null),
        new("DA_Grab_FilmReel", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_FilmReel", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_FilmReel.Grab_FilmReel", null, null), null, null, null),
        new("DA_Grab_FireWorksBox", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_FireWorksBox", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_FireWorksBox.Grab_FireWorksBox", null, 1d), null, null, null),
        new("DA_Grab_Flute", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Flute", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Flute.Grab_Flute", null, 1d), null, null, null),
        new("DA_Grab_Gasmask", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Gasmask", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Gasmask.Grab_Gasmask", null, null), null, null, null),
        new("DA_Grab_GlassBottle", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_GlassBottle", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_GlassBottle.Grab_GlassBottle", null, 1d), null, null, null),
        new("DA_Grab_GlassBottleWater", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_GlassBottleWater", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_GlassBottleWater.Grab_GlassBottleWater", null, 1d), null, null, null),
        new("DA_Grab_GlassBulb", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_GlassBulb", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_GlassBulb.Grab_GlassBulb", null, 1d), null, null, null),
        new("DA_Grab_GrapplingHook", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_GrapplingHook", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_GrapplingHook.Grab_GrapplingHook", null, 1.5d), null, null, null),
        new("DA_Grab_Grenade_Gas", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Grenade_Gas", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_GasGrenade.Grab_GasGrenade", null, null), null, null, null),
        new("DA_Grab_Grenade_Smoke", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Grenade_Smoke", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_SmokeGrenade.Grab_SmokeGrenade", null, null), null, null, null),
        new("DA_Grab_Grip", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Grip", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Grip.Grab_Grip", null, null), null, null, null),
        new("DA_Grab_Guitar", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Guitar", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_GuitarAcoustic.Grab_GuitarAcoustic", null, 2d), null, null, null),
        new("DA_Grab_Headphones", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Headphones", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Headphones.Grab_Headphones", null, 1d), null, null, null),
        new("DA_Grab_HealthSpray", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_HealthSpray", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_HealthSpray.Grab_HealthSpray", null, null), null, null, null),
        new("DA_Grab_IncendiaryGrenade", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_IncendiaryGrenade", "Items", null, new("/Game/Pioneer/Audio/Inventory/GrabItems/Grab_IncendiaryGrenade.Grab_IncendiaryGrenade", null, null), null, null, null),
    ];
}
