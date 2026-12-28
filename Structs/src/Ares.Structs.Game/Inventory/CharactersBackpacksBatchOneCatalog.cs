using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked material override entry from <c>next-batch-characters-backpacks-1.json</c>.
/// Unresolved import target paths remain explicitly <c>null</c>.
/// </summary>
public sealed record CharactersBackpacksBatch1MaterialOverrideDefinition(
    string SlotName,
    int ImportValue,
    bool IsNull,
    string? ResolvedPath);

/// <summary>
/// Verified cooked properties for a backpack container (<c>DA_CP_BackpackContainer_*</c>) or
/// attachment (<c>DA_VP_*</c>) data asset extracted from <c>next-batch-characters-backpacks-1.json</c>.
/// Unresolved object-reference import target paths and absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record CharactersBackpacksBatch1Definition(
    string Name,
    string DataAssetPackage,
    bool IsContainer,
    int? MeshImport,
    string? MeshPath,
    int? StaticMeshImport,
    string? StaticMeshPath,
    ImmutableArray<CharactersBackpacksBatch1MaterialOverrideDefinition>? MaterialOverrides,
    bool? OverrideAttachment);

/// <summary>
/// Characters backpacks batch 1 (25 packages / 25 complete exports: 1 container and 24 attachments)
/// extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under
/// <c>/Game/Pioneer/Characters/BackPacks/</c>. Unresolved import targets and absent fields remain
/// explicitly <c>null</c>.
/// </summary>
public static class CharactersBackpacksBatchOneCatalog
{
    /// <summary><c>DA_CP_BackpackContainer_ClosedAlpha_Base</c>.</summary>
    public static CharactersBackpacksBatch1Definition ContainerClosedAlphaBase { get; } = new(
        Name: "DA_CP_BackpackContainer_ClosedAlpha_Base",
        DataAssetPackage: "/Game/Pioneer/Characters/BackPacks/Containers/ClosedAlpha/Skins/Base/DA_CP_BackpackContainer_ClosedAlpha_Base",
        IsContainer: true,
        MeshImport: -7,
        MeshPath: null,
        StaticMeshImport: null,
        StaticMeshPath: null,
        MaterialOverrides: [new CharactersBackpacksBatch1MaterialOverrideDefinition(SlotName: "Backpack", ImportValue: -3, IsNull: false, ResolvedPath: null)],
        OverrideAttachment: true);

    /// <summary><c>DA_VP_Antenna</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentAntenna { get; } = new(
        Name: "DA_VP_Antenna",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Antenna/DA_VP_Antenna",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: [new CharactersBackpacksBatch1MaterialOverrideDefinition(SlotName: "None", ImportValue: 0, IsNull: true, ResolvedPath: null)],
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_AviatorMask_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentAviatorMask01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_AviatorMask_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/AviatorMask/DA_VP_BackpackAttachment_AviatorMask_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_BirdHouse_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentBirdHouse01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_BirdHouse_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/BirdHouse_01/DA_VP_BackpackAttachment_BirdHouse_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BlanketRoll</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentBlanketRoll { get; } = new(
        Name: "DA_VP_BlanketRoll",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/BlanketRoll/BlanketRoll/DA_VP_BlanketRoll",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_BoxingGloves_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentBoxingGloves01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_BoxingGloves_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/BoxingGloves_01/DA_VP_BackpackAttachment_BoxingGloves_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_Briefcase_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentBriefcase01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_Briefcase_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/BriefCase/DA_VP_BackpackAttachment_Briefcase_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_Bucket_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentBucket01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_Bucket_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Bucket/DA_VP_BackpackAttachment_Bucket_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_CanSixPack_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentCanSixPack01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_CanSixPack_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/CanSixPack/DA_VP_BackpackAttachment_CanSixPack_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_Canteen_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentCanteen01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_Canteen_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Canteen/DA_VP_BackpackAttachment_Canteen_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_CarbideLamp_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentCarbideLamp01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_CarbideLamp_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/CarbideLamp_01/DA_VP_BackpackAttachment_CarbideLamp_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_Cauldron_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentCauldron01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_Cauldron_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Cauldron/DA_VP_BackpackAttachment_Cauldron_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_CeramicVase_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentCeramicVase01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_CeramicVase_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/CeramicVase_01/DA_VP_BackpackAttachment_CeramicVase_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_CircularSaw_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentCircularSaw01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_CircularSaw_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/CircularSaw_01/DA_VP_BackpackAttachment_CircularSaw_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_DivingFins</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentDivingFins { get; } = new(
        Name: "DA_VP_BackpackAttachment_DivingFins",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/DivingFins/DA_VP_BackpackAttachment_DivingFins",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_Drum</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentDrum { get; } = new(
        Name: "DA_VP_Drum",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Drum/DA_VP_Drum",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: [new CharactersBackpacksBatch1MaterialOverrideDefinition(SlotName: "None", ImportValue: 0, IsNull: true, ResolvedPath: null)],
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_FaxMachine_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentFaxMachine01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_FaxMachine_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/FaxMachine/DA_VP_BackpackAttachment_FaxMachine_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_FaxMachineDark_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentFaxMachineDark01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_FaxMachineDark_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/FaxMachineDark_01/DA_VP_BackpackAttachment_FaxMachineDark_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_FieldKitchen_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentFieldKitchen01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_FieldKitchen_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/FieldKitchen/DA_VP_BackpackAttachment_FieldKitchen_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_FirstAidKit</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentFirstAidKit { get; } = new(
        Name: "DA_VP_BackpackAttachment_FirstAidKit",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/FirstAidKit/DA_VP_BackpackAttachment_FirstAidKit",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: [new CharactersBackpacksBatch1MaterialOverrideDefinition(SlotName: "None", ImportValue: 0, IsNull: true, ResolvedPath: null)],
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_FishTrap_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentFishTrap01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_FishTrap_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/FishTrap_01/DA_VP_BackpackAttachment_FishTrap_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_FlightRecorder_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentFlightRecorder01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_FlightRecorder_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/FlightRecorder_01/DA_VP_BackpackAttachment_FlightRecorder_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_Football_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentFootball01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_Football_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/Football/DA_VP_BackpackAttachment_Football_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_FuelCanister_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentFuelCanister01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_FuelCanister_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/FuelCanister/DA_VP_BackpackAttachment_FuelCanister_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary><c>DA_VP_BackpackAttachment_GameConsole_01_A</c>.</summary>
    public static CharactersBackpacksBatch1Definition AttachmentGameConsole01A { get; } = new(
        Name: "DA_VP_BackpackAttachment_GameConsole_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Attachments/GameConsole_01/DA_VP_BackpackAttachment_GameConsole_01_A",
        IsContainer: false,
        MeshImport: null,
        MeshPath: null,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        MaterialOverrides: null,
        OverrideAttachment: null);

    /// <summary>All 25 extracted backpack container and attachment definitions in batch 1.</summary>
    public static ImmutableArray<CharactersBackpacksBatch1Definition> All { get; } =
    [
        ContainerClosedAlphaBase,
        AttachmentAntenna,
        AttachmentAviatorMask01A,
        AttachmentBirdHouse01A,
        AttachmentBlanketRoll,
        AttachmentBoxingGloves01A,
        AttachmentBriefcase01A,
        AttachmentBucket01A,
        AttachmentCanSixPack01A,
        AttachmentCanteen01A,
        AttachmentCarbideLamp01A,
        AttachmentCauldron01A,
        AttachmentCeramicVase01A,
        AttachmentCircularSaw01A,
        AttachmentDivingFins,
        AttachmentDrum,
        AttachmentFaxMachine01A,
        AttachmentFaxMachineDark01A,
        AttachmentFieldKitchen01A,
        AttachmentFirstAidKit,
        AttachmentFishTrap01A,
        AttachmentFlightRecorder01A,
        AttachmentFootball01A,
        AttachmentFuelCanister01A,
        AttachmentGameConsole01A
    ];
}
