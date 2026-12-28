namespace Ares.Structs.Game.Effects;

/// <summary>
/// Extracted <c>AudioSettings</c> block preserving absent fields as <see langword="null"/>.
/// </summary>
public sealed record EffectsDataAssetsBatch16AudioSettings(
    bool? AttachToComponent,
    int? AttachmentRule,
    string? DefaultSoundPath,
    double? FadeOutTime);

/// <summary>
/// Extracted <c>ScriptImport:8161d736ce20790</c> export from <c>/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_*</c>.
/// </summary>
public sealed record EffectsDataAssetsBatch16Entry(
    string AssetName,
    string PackagePath,
    string ExportName,
    EffectsDataAssetsBatch16AudioSettings AudioSettings);

/// <summary>
/// Verified catalog for extracted batch 16 from <c>/Game/Pioneer/Effects/DataAssets/</c> (25 packages / 25 exports).
/// </summary>
public static class EffectsDataAssetsBatch16Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 25;
    public const int CompleteExportCount = 25;

    public static IReadOnlyList<EffectsDataAssetsBatch16Entry> Entries { get; } =
    [
        new("DA_Grab_JoltMine", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_JoltMine", "DA_Grab_JoltMine", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_JoltMine.Grab_JoltMine", null)),
        new("DA_Grab_JumpMine", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_JumpMine", "DA_Grab_JumpMine", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_JumpMine.Grab_JumpMine", null)),
        new("DA_Grab_Lantern", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Lantern", "DA_Grab_Lantern", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Lantern.Grab_Lantern", 1)),
        new("DA_Grab_LeatherShoe", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_LeatherShoe", "DA_Grab_LeatherShoe", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_LeatherShoe.Grab_LeatherShoe", null)),
        new("DA_Grab_Mag_Light", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Mag_Light", "DA_Grab_Mag_Light", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Mag_Light.Grab_Mag_Light", 1)),
        new("DA_Grab_Mag_Medium", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Mag_Medium", "DA_Grab_Mag_Medium", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Mag_Medium.Grab_Mag_Medium", 1)),
        new("DA_Grab_Mag_Shotgun", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Mag_Shotgun", "DA_Grab_Mag_Shotgun", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_Mag_Medium.Grab_Mag_Medium", 1)),
        new("DA_Grab_MechanicalParts", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MechanicalParts", "DA_Grab_MechanicalParts", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_MechanicalParts.Grab_MechanicalParts", 1)),
        new("DA_Grab_MetalBottleWater", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MetalBottleWater", "DA_Grab_MetalBottleWater", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_MetalBottleWater.Grab_MetalBottleWater", 1)),
        new("DA_Grab_MetalBoxSolid", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MetalBoxSolid", "DA_Grab_MetalBoxSolid", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_MetalBoxSolid.Grab_MetalBoxSolid", 1)),
        new("DA_Grab_MetalBoxWater", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MetalBoxWater", "DA_Grab_MetalBoxWater", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_MetalBoxWater.Grab_MetalBoxWater", 1)),
        new("DA_Grab_MetalCanister", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MetalCanister", "DA_Grab_MetalCanister", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_MetalCanister.Grab_MetalCanister", null)),
        new("DA_Grab_MetalLeakyCanister", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MetalLeakyCanister", "DA_Grab_MetalLeakyCanister", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_MetalLeakyCanister.Grab_MetalLeakyCanister", null)),
        new("DA_Grab_MetalPartSmall", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MetalPartSmall", "DA_Grab_MetalPartSmall", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_MetalPartSmall.Grab_MetalPartSmall", null)),
        new("DA_Grab_MetalPlates", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MetalPlates", "DA_Grab_MetalPlates", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_MetalPlates.Grab_MetalPlates", 1)),
        new("DA_Grab_MetalPliars", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MetalPliars", "DA_Grab_MetalPliars", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_MetalPliars.Grab_MetalPliars", 1)),
        new("DA_Grab_MetalScrap", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MetalScrap", "DA_Grab_MetalScrap", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_ScrapMetalBox.Grab_ScrapMetalBox", null)),
        new("DA_Grab_MetalScrewsBolts", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MetalScrewsBolts", "DA_Grab_MetalScrewsBolts", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_MetalScrewsBolts.Grab_MetalScrewsBolts", 1)),
        new("DA_Grab_MetalThermosThick", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MetalThermosThick", "DA_Grab_MetalThermosThick", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_MetalThermosThick.Grab_MetalThermosThick", null)),
        new("DA_Grab_MetalThermosThin", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MetalThermosThin", "DA_Grab_MetalThermosThin", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_MetalThermosThin.Grab_MetalThermosThin", null)),
        new("DA_Grab_MusicBox", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_MusicBox", "DA_Grab_MusicBox", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_MusicBox.Grab_MusicBox", null)),
        new("DA_Grab_OldBatteries", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_OldBatteries", "DA_Grab_OldBatteries", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_MetalBatteries.Grab_MetalBatteries", null)),
        new("DA_Grab_PaperBox", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_PaperBox", "DA_Grab_PaperBox", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_PaperBox.Grab_PaperBox", 1)),
        new("DA_Grab_Plant", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_Plant", "DA_Grab_Plant", new(true, 2, "/Game/Pioneer/Audio/Interactables/Scavenging/Scavenge_Plant_Complete.Scavenge_Plant_Complete", null)),
        new("DA_Grab_PlasticBottleWater", "/Game/Pioneer/Effects/DataAssets/Items/DA_Grab_PlasticBottleWater", "DA_Grab_PlasticBottleWater", new(true, 2, "/Game/Pioneer/Audio/Inventory/GrabItems/Grab_PlasticBottleWater.Grab_PlasticBottleWater", 1)),
    ];
}
