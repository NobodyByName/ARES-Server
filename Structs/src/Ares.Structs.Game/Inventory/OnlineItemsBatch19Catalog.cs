using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_OutpostFurnitureRecipeUnlock_*</c> asset in online items batch 19.</summary>
public sealed record OnlineItemBatch19PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>Verified cooked properties for a <c>DA_OI_OutpostFurnitureRecipeUnlock_*</c> asset in online items batch 19.</summary>
public sealed record OnlineItemBatch19ObjectDefinition(
    string Name,
    string DataAssetPackage,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified cooked properties for a nested <c>UIUnlockMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_*</c> package in online items batch 19.
/// Absent or undecoded outer properties remain <c>null</c>.
/// </summary>
public sealed record OnlineItemBatch19MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string? UnlockDescriptionNamespace,
    string? UnlockDescriptionKey,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Online item outpost furniture recipe unlock definitions (batch 19, 25 packages) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class OnlineItemsBatch19Catalog
{
    private static readonly ImmutableArray<string> s_sharedTags =
    [
        "Item.Flag.Unlock",
        "Item.Flag.Persistent",
        "Outpost.ItemType.Unlock",
        "Online.Release.2.0",
    ];

    private const string SharedDescriptionNamespace = "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory";
    private const string SharedDescriptionKey = "ID_INVENTORY_MISSING_FURNITUREBLUEPRINT";

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Res_DrawerMedical_01_A</c>.</summary>
    public static OnlineItemBatch19ObjectDefinition OiResDrawerMedical01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Res_DrawerMedical_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_DrawerMedical_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Res_DrawerMedical_01_A",
        DevelopmentAvailability: 2,
        Tags: s_sharedTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Res_DrawerMedical_01_A</c>.</summary>
    public static OnlineItemBatch19PersistenceDefinition PersistenceResDrawerMedical01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Res_DrawerMedical_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_DrawerMedical_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Res_DrawerMedical_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Res_DrawerMedical_01_A",
        AssetId: -448446271);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_DrawerMedical_01_A</c>.</summary>
    public static OnlineItemBatch19MetaDataDefinition UiResDrawerMedical01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_DrawerMedical_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_DrawerMedical_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_DrawerMedical_01_A",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Res_Drawer_01_A</c>.</summary>
    public static OnlineItemBatch19ObjectDefinition OiResDrawer01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Res_Drawer_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Drawer_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Res_Drawer_01_A",
        DevelopmentAvailability: 2,
        Tags: s_sharedTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Drawer_01_A</c>.</summary>
    public static OnlineItemBatch19PersistenceDefinition PersistenceResDrawer01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Drawer_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Drawer_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Drawer_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Res_Drawer_01_A",
        AssetId: 1462501760);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Drawer_01_A</c>.</summary>
    public static OnlineItemBatch19MetaDataDefinition UiResDrawer01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Drawer_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Drawer_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Drawer_01_A",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Res_Piano_01_A</c>.</summary>
    public static OnlineItemBatch19ObjectDefinition OiResPiano01A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Res_Piano_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Piano_01_A/DA_OI_OutpostFurnitureRecipeUnlock_Res_Piano_01_A",
        DevelopmentAvailability: 2,
        Tags: s_sharedTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Piano_01_A</c>.</summary>
    public static OnlineItemBatch19PersistenceDefinition PersistenceResPiano01A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Piano_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Piano_01_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Piano_01_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Res_Piano_01_A",
        AssetId: -2027493320);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Piano_01_A</c>.</summary>
    public static OnlineItemBatch19MetaDataDefinition UiResPiano01A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Piano_01_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Piano_01_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Piano_01_A",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A</c>.</summary>
    public static OnlineItemBatch19ObjectDefinition OiResSofa01Y150A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Sofa_01_Y150_A/DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A",
        DevelopmentAvailability: 2,
        Tags: s_sharedTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A</c>.</summary>
    public static OnlineItemBatch19PersistenceDefinition PersistenceResSofa01Y150A { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Sofa_01_Y150_A/DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Res_Sofa_01_Y150_A",
        AssetId: -1323949623);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A</c>.</summary>
    public static OnlineItemBatch19MetaDataDefinition UiResSofa01Y150A { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Sofa_01_Y150_A/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns</c>.</summary>
    public static OnlineItemBatch19ObjectDefinition OiResSofa01Y150APatterns { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Sofa_01_Y150_A_Patterns/DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns",
        DevelopmentAvailability: 2,
        Tags: s_sharedTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns</c>.</summary>
    public static OnlineItemBatch19PersistenceDefinition PersistenceResSofa01Y150APatterns { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Sofa_01_Y150_A_Patterns/DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Res_Sofa_01_Y150_A_Patterns",
        AssetId: 1591994055);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns</c>.</summary>
    public static OnlineItemBatch19MetaDataDefinition UiResSofa01Y150APatterns { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Sofa_01_Y150_A_Patterns/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Geo</c>.</summary>
    public static OnlineItemBatch19ObjectDefinition OiResSofa01Y150APatternsGeo { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Geo",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Sofa_01_Y150_A_Patterns_Geo/DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Geo",
        DevelopmentAvailability: 2,
        Tags: s_sharedTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Geo</c>.</summary>
    public static OnlineItemBatch19PersistenceDefinition PersistenceResSofa01Y150APatternsGeo { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Geo",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Sofa_01_Y150_A_Patterns_Geo/DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Geo",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Res_Sofa_01_Y150_A_Patterns_Geo",
        AssetId: -884831517);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Geo</c>.</summary>
    public static OnlineItemBatch19MetaDataDefinition UiResSofa01Y150APatternsGeo { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Geo",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Sofa_01_Y150_A_Patterns_Geo/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Geo",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Green_Grometry</c> (verbatim asset spelling).</summary>
    public static OnlineItemBatch19ObjectDefinition OiResSofa01Y150APatternsGreenGrometry { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Green_Grometry",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Sofa_01_Y150_A_Patterns_Green_Grometry/DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Green_Grometry",
        DevelopmentAvailability: 2,
        Tags: s_sharedTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Green_Grometry</c> (verbatim asset spelling).</summary>
    public static OnlineItemBatch19PersistenceDefinition PersistenceResSofa01Y150APatternsGreenGrometry { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Green_Grometry",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Sofa_01_Y150_A_Patterns_Green_Grometry/DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Green_Grometry",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Res_Sofa_01_Y150_A_Patterns_Green_Grometry",
        AssetId: -1493748755);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Green_Grometry</c> (verbatim asset spelling).</summary>
    public static OnlineItemBatch19MetaDataDefinition UiResSofa01Y150APatternsGreenGrometry { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Green_Grometry",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Sofa_01_Y150_A_Patterns_Green_Grometry/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_Patterns_Green_Grometry",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_ResearchCompany_BC</c>.</summary>
    public static OnlineItemBatch19ObjectDefinition OiResSofa01Y150AResearchCompanyBc { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_ResearchCompany_BC",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Sofa_01_Y150_A_ResearchCompany_BC/DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_ResearchCompany_BC",
        DevelopmentAvailability: 2,
        Tags: s_sharedTags,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_ResearchCompany_BC</c>.</summary>
    public static OnlineItemBatch19PersistenceDefinition PersistenceResSofa01Y150AResearchCompanyBc { get; } = new(
        Name: "DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_ResearchCompany_BC",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Sofa_01_Y150_A_ResearchCompany_BC/DA_Persistence_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_ResearchCompany_BC",
        IdentifierTag: "Online.Item.Unlock.OutpostFurniture.Res_Sofa_01_Y150_A_ResearchCompany_BC",
        AssetId: -518266963);

    /// <summary><c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_ResearchCompany_BC</c>.</summary>
    public static OnlineItemBatch19MetaDataDefinition UiResSofa01Y150AResearchCompanyBc { get; } = new(
        Name: "DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_ResearchCompany_BC",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Sofa_01_Y150_A_ResearchCompany_BC/DA_UIMetaData_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y150_A_ResearchCompany_BC",
        UnlockDescriptionNamespace: SharedDescriptionNamespace,
        UnlockDescriptionKey: SharedDescriptionKey,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y300_A</c>.</summary>
    public static OnlineItemBatch19ObjectDefinition OiResSofa01Y300A { get; } = new(
        Name: "DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y300_A",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Unlocks/Res_Sofa_01_Y300_A/DA_OI_OutpostFurnitureRecipeUnlock_Res_Sofa_01_Y300_A",
        DevelopmentAvailability: 2,
        Tags: s_sharedTags,
        PersistenceDataAssetPath: null);

    /// <summary>All 9 extracted <c>DA_OI_OutpostFurnitureRecipeUnlock_*</c> definitions in batch 19.</summary>
    public static ImmutableArray<OnlineItemBatch19ObjectDefinition> ObjectEntries { get; } =
    [
        OiResDrawerMedical01A,
        OiResDrawer01A,
        OiResPiano01A,
        OiResSofa01Y150A,
        OiResSofa01Y150APatterns,
        OiResSofa01Y150APatternsGeo,
        OiResSofa01Y150APatternsGreenGrometry,
        OiResSofa01Y150AResearchCompanyBc,
        OiResSofa01Y300A,
    ];

    /// <summary>All 8 extracted <c>DA_Persistence_OutpostFurnitureRecipeUnlock_*</c> definitions in batch 19.</summary>
    public static ImmutableArray<OnlineItemBatch19PersistenceDefinition> PersistenceEntries { get; } =
    [
        PersistenceResDrawerMedical01A,
        PersistenceResDrawer01A,
        PersistenceResPiano01A,
        PersistenceResSofa01Y150A,
        PersistenceResSofa01Y150APatterns,
        PersistenceResSofa01Y150APatternsGeo,
        PersistenceResSofa01Y150APatternsGreenGrometry,
        PersistenceResSofa01Y150AResearchCompanyBc,
    ];

    /// <summary>All 8 extracted <c>DA_UIMetaData_OutpostFurnitureRecipeUnlock_*</c> definitions in batch 19.</summary>
    public static ImmutableArray<OnlineItemBatch19MetaDataDefinition> MetaDataEntries { get; } =
    [
        UiResDrawerMedical01A,
        UiResDrawer01A,
        UiResPiano01A,
        UiResSofa01Y150A,
        UiResSofa01Y150APatterns,
        UiResSofa01Y150APatternsGeo,
        UiResSofa01Y150APatternsGreenGrometry,
        UiResSofa01Y150AResearchCompanyBc,
    ];
}
