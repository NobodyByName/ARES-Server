using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_Item_Research_*</c> data asset and its companion
/// <c>BP_Item_Research_*</c> Blueprint CDO from <c>next-batch-research-2.json</c>. Absent, null, and unresolved
/// fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ExtractedFinalResearchItemDefinition(
    string Name,
    string BlueprintPackage,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    ImmutableArray<string> MaterialOverrides,
    int ItemCategory,
    bool CanDrop,
    int DevelopmentAvailability,
    double? Weight,
    int? Purpose,
    string? DialogueObjectTag,
    ImmutableArray<string>? InventoryItemTypeTags,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string> Tags,
    int BlueprintItemDataAssetImport,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    bool BlueprintCdoReadComplete,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified final batch of five Ascended research unlock item definitions extracted from cooked
/// <c>next-batch-research-2.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedFinalResearchItems
{
    private const string SharedPickupMesh =
        "/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/SM_AscendedFolder_01_A.SM_AscendedFolder_01_A";

    private static readonly ImmutableArray<string> s_sharedTags =
        ["Research.ItemType.Unlock", "Online.Release.2.0"];

    /// <summary>Ascended SemiAuto research unlock — <c>Ascended_SemiAuto</c>.</summary>
    public static ExtractedFinalResearchItemDefinition AscendedSemiAuto { get; } =
        new ExtractedFinalResearchItemDefinition(
            Name: "Ascended_SemiAuto",
            BlueprintPackage: "/Game/Pioneer/Items/Research/Ascended_SemiAuto/BP_Item_Research_Ascended_SemiAuto",
            DataAssetPackage: "/Game/Pioneer/Items/Research/Ascended_SemiAuto/DA_Item_Research_Ascended_SemiAuto",
            ItemClass: "/Game/Pioneer/Items/Research/Ascended_SemiAuto/BP_Item_Research_Ascended_SemiAuto.BP_Item_Research_Ascended_SemiAuto_C",
            DefaultPickupMesh: SharedPickupMesh,
            MaterialOverrides: ["/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_SemiAuto_A_01.MI_AscendedFolder_SemiAuto_A_01"],
            ItemCategory: 19,
            CanDrop: false,
            DevelopmentAvailability: 2,
            Weight: null,
            Purpose: null,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            DropTags: null,
            Tags: s_sharedTags,
            BlueprintItemDataAssetImport: -7,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Ascended SlugRounds research unlock — <c>Ascended_SlugRounds</c>.</summary>
    public static ExtractedFinalResearchItemDefinition AscendedSlugRounds { get; } =
        new ExtractedFinalResearchItemDefinition(
            Name: "Ascended_SlugRounds",
            BlueprintPackage: "/Game/Pioneer/Items/Research/Ascended_SlugRounds/BP_Item_Research_Ascended_SlugRounds",
            DataAssetPackage: "/Game/Pioneer/Items/Research/Ascended_SlugRounds/DA_Item_Research_Ascended_SlugRounds",
            ItemClass: "/Game/Pioneer/Items/Research/Ascended_SlugRounds/BP_Item_Research_Ascended_SlugRounds.BP_Item_Research_Ascended_SlugRounds_C",
            DefaultPickupMesh: SharedPickupMesh,
            MaterialOverrides: ["/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_SlugRounds_A_01.MI_AscendedFolder_SlugRounds_A_01"],
            ItemCategory: 19,
            CanDrop: false,
            DevelopmentAvailability: 2,
            Weight: null,
            Purpose: null,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            DropTags: null,
            Tags: s_sharedTags,
            BlueprintItemDataAssetImport: -7,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Ascended SprintShooting research unlock — <c>Ascended_SprintShooting</c>.</summary>
    public static ExtractedFinalResearchItemDefinition AscendedSprintShooting { get; } =
        new ExtractedFinalResearchItemDefinition(
            Name: "Ascended_SprintShooting",
            BlueprintPackage: "/Game/Pioneer/Items/Research/Ascended_SprintShooting/BP_Item_Research_Ascended_SprintShooting",
            DataAssetPackage: "/Game/Pioneer/Items/Research/Ascended_SprintShooting/DA_Item_Research_Ascended_SprintShooting",
            ItemClass: "/Game/Pioneer/Items/Research/Ascended_SprintShooting/BP_Item_Research_Ascended_SprintShooting.BP_Item_Research_Ascended_SprintShooting_C",
            DefaultPickupMesh: SharedPickupMesh,
            MaterialOverrides: ["/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_SprintShooting_A_01.MI_AscendedFolder_SprintShooting_A_01"],
            ItemCategory: 19,
            CanDrop: false,
            DevelopmentAvailability: 2,
            Weight: null,
            Purpose: null,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            DropTags: null,
            Tags: s_sharedTags,
            BlueprintItemDataAssetImport: -7,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Ascended StraightBolt research unlock — <c>Ascended_StraightBolt</c>.</summary>
    public static ExtractedFinalResearchItemDefinition AscendedStraightBolt { get; } =
        new ExtractedFinalResearchItemDefinition(
            Name: "Ascended_StraightBolt",
            BlueprintPackage: "/Game/Pioneer/Items/Research/Ascended_StraightBolt/BP_Item_Research_Ascended_StraightBolt",
            DataAssetPackage: "/Game/Pioneer/Items/Research/Ascended_StraightBolt/DA_Item_Research_Ascended_StraightBolt",
            ItemClass: "/Game/Pioneer/Items/Research/Ascended_StraightBolt/BP_Item_Research_Ascended_StraightBolt.BP_Item_Research_Ascended_StraightBolt_C",
            DefaultPickupMesh: SharedPickupMesh,
            MaterialOverrides: ["/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_StraightBolt_A_01.MI_AscendedFolder_StraightBolt_A_01"],
            ItemCategory: 19,
            CanDrop: false,
            DevelopmentAvailability: 2,
            Weight: null,
            Purpose: null,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            DropTags: null,
            Tags: s_sharedTags,
            BlueprintItemDataAssetImport: -7,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Ascended XRounds research unlock — <c>Ascended_XRounds</c>.</summary>
    public static ExtractedFinalResearchItemDefinition AscendedXRounds { get; } =
        new ExtractedFinalResearchItemDefinition(
            Name: "Ascended_XRounds",
            BlueprintPackage: "/Game/Pioneer/Items/Research/Ascended_XRounds/BP_Item_Research_Ascended_XRounds",
            DataAssetPackage: "/Game/Pioneer/Items/Research/Ascended_XRounds/DA_Item_Research_Ascended_XRounds",
            ItemClass: "/Game/Pioneer/Items/Research/Ascended_XRounds/BP_Item_Research_Ascended_XRounds.BP_Item_Research_Ascended_XRounds_C",
            DefaultPickupMesh: SharedPickupMesh,
            MaterialOverrides: ["/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_XRounds_A_01.MI_AscendedFolder_XRounds_A_01"],
            ItemCategory: 19,
            CanDrop: false,
            DevelopmentAvailability: 2,
            Weight: null,
            Purpose: null,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            DropTags: null,
            Tags: s_sharedTags,
            BlueprintItemDataAssetImport: -7,
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            BlueprintCdoReadComplete: true,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All five verified final research unlock item definitions from <c>next-batch-research-2.json</c>.</summary>
    public static ImmutableArray<ExtractedFinalResearchItemDefinition> All { get; } =
    [
        AscendedSemiAuto,
        AscendedSlugRounds,
        AscendedSprintShooting,
        AscendedStraightBolt,
        AscendedXRounds,
    ];
}
