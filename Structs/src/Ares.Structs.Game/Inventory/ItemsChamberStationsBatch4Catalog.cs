using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted chamber station <c>PersistenceDataAsset</c> in batch 4.
/// </summary>
public sealed record ItemsChamberStationsBatch4PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked properties for an extracted chamber station <c>DA_UIMetaData_*</c> package in batch 4.
/// Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> refs, absent fields, and empty <c>Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsChamberStationsBatch4StationUiDefinition(
    string Name,
    string DataAssetPackage,
    string? OuterUiMetaDataAsset,
    string? PersistenceDataAsset,
    string ItemNameNamespace,
    string ItemNameKey,
    string? ItemNameSource,
    string? DescriptionNamespace,
    string? DescriptionKey,
    string? DescriptionSource,
    int UpgradeLevel,
    ImmutableArray<string> DisplayTags,
    string? TinyIconPath,
    string IconPath,
    string BigIconPath,
    int? Flags);

/// <summary>
/// Verified cooked properties for an extracted chamber station unlock <c>DA_UIMetaData_*Unlock_*</c> package in batch 4.
/// Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> refs, and empty <c>Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsChamberStationsBatch4UnlockUiDefinition(
    string Name,
    string DataAssetPackage,
    string? OuterUiMetaDataAsset,
    string? PersistenceDataAsset,
    string UnlockDescriptionNamespace,
    string UnlockDescriptionKey,
    string? UnlockDescriptionSource);

/// <summary>
/// Extracted chamber station definitions (batch 4: 12 persistence, 9 station UI, 4 unlock UI packages; 47 exports)
/// from cooked <c>/Game/Pioneer/Items/ChamberStations/</c> assets in Arc Raiders 2.3.0 (UE 5.7.4, CL1438640).
/// Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> refs, absent fields, and empty <c>Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public static class ItemsChamberStationsBatch4Catalog
{
    /// <summary>All 12 extracted <c>DA_Persistence_*</c> definitions in batch 4.</summary>
    public static ImmutableArray<ItemsChamberStationsBatch4PersistenceDefinition> AllPersistence { get; } = ImmutableArray.Create<ItemsChamberStationsBatch4PersistenceDefinition>(
        new ItemsChamberStationsBatch4PersistenceDefinition("DA_Persistence_ResourceGenerator_02", "/Game/Pioneer/Items/ChamberStations/ResourceGenerator_02/DA_Persistence_ResourceGenerator_02", "Online.Item.ChamberStation.ResourceGenerator_02", 2041317243),
        new ItemsChamberStationsBatch4PersistenceDefinition("DA_Persistence_ResourceGenerator_01", "/Game/Pioneer/Items/ChamberStations/ResourceGenerator_01/DA_Persistence_ResourceGenerator_01", "Online.Item.ChamberStation.ResourceGenerator_01", 1657228973),
        new ItemsChamberStationsBatch4PersistenceDefinition("DA_Persistence_ChamberStation_ResearchStation_04", "/Game/Pioneer/Items/ChamberStations/ResearchStation_04/DA_Persistence_ChamberStation_ResearchStation_04", "Online.Item.ChamberStation.ResearchStation_04", -1861284649),
        new ItemsChamberStationsBatch4PersistenceDefinition("DA_Persistence_ChamberStation_ResearchStation_03", "/Game/Pioneer/Items/ChamberStations/ResearchStation_03/DA_Persistence_ChamberStation_ResearchStation_03", "Online.Item.ChamberStation.ResearchStation_03", 875476422),
        new ItemsChamberStationsBatch4PersistenceDefinition("DA_Persistence_ChamberStation_ResearchStation_02", "/Game/Pioneer/Items/ChamberStations/ResearchStation_02/DA_Persistence_ChamberStation_ResearchStation_02", "Online.Item.ChamberStation.ResearchStation_02", -1996890959),
        new ItemsChamberStationsBatch4PersistenceDefinition("DA_Persistence_ChamberStation_ResearchStation_01", "/Game/Pioneer/Items/ChamberStations/ResearchStation_01/DA_Persistence_ChamberStation_ResearchStation_01", "Online.Item.ChamberStation.ResearchStation_01", 117037428),
        new ItemsChamberStationsBatch4PersistenceDefinition("DA_Persistence_RepairStation_01", "/Game/Pioneer/Items/ChamberStations/RepairStation_01/DA_Persistence_RepairStation_01", "Online.Item.ChamberStation.RepairStation01", -1219661902),
        new ItemsChamberStationsBatch4PersistenceDefinition("DA_Persistence_ChamberStation_RecycleStation_03", "/Game/Pioneer/Items/ChamberStations/RecycleStation_03/DA_Persistence_ChamberStation_RecycleStation_03", "Online.Item.ChamberStation.RecycleStation_03", 884606596),
        new ItemsChamberStationsBatch4PersistenceDefinition("DA_Persistence_ChamberStation_RecycleStation_02", "/Game/Pioneer/Items/ChamberStations/RecycleStation_02/DA_Persistence_ChamberStation_RecycleStation_02", "Online.Item.ChamberStation.RecycleStation_02", 1429680542),
        new ItemsChamberStationsBatch4PersistenceDefinition("DA_Persistence_RecycleStation_01", "/Game/Pioneer/Items/ChamberStations/RecycleStation_01/DA_Persistence_RecycleStation_01", "Online.Item.ChamberStation.RecycleStation01", -1312166725),
        new ItemsChamberStationsBatch4PersistenceDefinition("DA_Persistence_ChamberStation_PotionStation_05", "/Game/Pioneer/Items/ChamberStations/PotionStation_05/DA_Persistence_ChamberStation_PotionStation_05", "Online.Item.ChamberStation.PotionStation_05", 1700343893),
        new ItemsChamberStationsBatch4PersistenceDefinition("DA_Persistence_ChamberStation_PotionStation_04", "/Game/Pioneer/Items/ChamberStations/PotionStation_04/DA_Persistence_ChamberStation_PotionStation_04", "Online.Item.ChamberStation.PotionStation_04", 1179358295)
    );

    /// <summary>All 9 extracted station <c>DA_UIMetaData_*</c> definitions in batch 4.</summary>
    public static ImmutableArray<ItemsChamberStationsBatch4StationUiDefinition> AllStationUi { get; } = ImmutableArray.Create<ItemsChamberStationsBatch4StationUiDefinition>(
        new ItemsChamberStationsBatch4StationUiDefinition(
            Name: "DA_UIMetaData_ResourceGenerator_01",
            DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/ResourceGenerator_01/DA_UIMetaData_ResourceGenerator_01",
            OuterUiMetaDataAsset: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_Chambers.ST_Chambers",
            ItemNameKey: "ID_CHAMBERS_RESOURCE_GEN_TITLE",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Chambers.ST_Chambers",
            DescriptionKey: "ID_CHAMBERS_RESOURCE_GEN_UPGRADE_DESCRIPTION_BASICHAUL",
            DescriptionSource: null,
            UpgradeLevel: 1,
            DisplayTags: ImmutableArray.Create("UI.ItemClassification.Category.Generator"),
            TinyIconPath: "/Game/Pioneer/UI/Assets/Crafting/T_UI_Category_Scrappy.T_UI_Category_Scrappy",
            IconPath: "/Game/Pioneer/UI/Assets/Crafting/T_UI_ResourceGenerator.T_UI_ResourceGenerator",
            BigIconPath: "/Game/Pioneer/UI/Assets/Crafting/T_UI_ResourceGenerator.T_UI_ResourceGenerator",
            Flags: null),
        new ItemsChamberStationsBatch4StationUiDefinition(
            Name: "DA_UIMetaData_ChamberStation_ResearchStation_04",
            DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/ResearchStation_04/DA_UIMetaData_ChamberStation_ResearchStation_04",
            OuterUiMetaDataAsset: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            ItemNameKey: "ID_CHAMBERSTATIONS_RESEARCH_STATION",
            ItemNameSource: null,
            DescriptionNamespace: null,
            DescriptionKey: null,
            DescriptionSource: null,
            UpgradeLevel: 4,
            DisplayTags: ImmutableArray.Create("UI.ItemClassification.Category.Generator"),
            TinyIconPath: "/Game/Pioneer/UI/Assets/Crafting/T_UI_Icon_Research_Station.T_UI_Icon_Research_Station",
            IconPath: "/Game/Pioneer/Items/ChamberStations/ResearchStation_04/T_UI_Icon_ChamberStation_ResearchStation_04.T_UI_Icon_ChamberStation_ResearchStation_04",
            BigIconPath: "/Game/Pioneer/Items/ChamberStations/ResearchStation_04/T_UI_Icon_ChamberStation_ResearchStation_04.T_UI_Icon_ChamberStation_ResearchStation_04",
            Flags: 8),
        new ItemsChamberStationsBatch4StationUiDefinition(
            Name: "DA_UIMetaData_ChamberStation_ResearchStation_03",
            DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/ResearchStation_03/DA_UIMetaData_ChamberStation_ResearchStation_03",
            OuterUiMetaDataAsset: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            ItemNameKey: "ID_CHAMBERSTATIONS_RESEARCH_STATION",
            ItemNameSource: null,
            DescriptionNamespace: null,
            DescriptionKey: null,
            DescriptionSource: null,
            UpgradeLevel: 3,
            DisplayTags: ImmutableArray.Create("UI.ItemClassification.Category.Generator"),
            TinyIconPath: "/Game/Pioneer/UI/Assets/Crafting/T_UI_Icon_Research_Station.T_UI_Icon_Research_Station",
            IconPath: "/Game/Pioneer/Items/ChamberStations/ResearchStation_03/T_UI_Icon_ChamberStation_ResearchStation_03.T_UI_Icon_ChamberStation_ResearchStation_03",
            BigIconPath: "/Game/Pioneer/Items/ChamberStations/ResearchStation_03/T_UI_Icon_ChamberStation_ResearchStation_03.T_UI_Icon_ChamberStation_ResearchStation_03",
            Flags: 8),
        new ItemsChamberStationsBatch4StationUiDefinition(
            Name: "DA_UIMetaData_ChamberStation_ResearchStation_02",
            DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/ResearchStation_02/DA_UIMetaData_ChamberStation_ResearchStation_02",
            OuterUiMetaDataAsset: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            ItemNameKey: "ID_CHAMBERSTATIONS_RESEARCH_STATION",
            ItemNameSource: null,
            DescriptionNamespace: null,
            DescriptionKey: null,
            DescriptionSource: null,
            UpgradeLevel: 2,
            DisplayTags: ImmutableArray.Create("UI.ItemClassification.Category.Generator"),
            TinyIconPath: "/Game/Pioneer/UI/Assets/Crafting/T_UI_Icon_Research_Station.T_UI_Icon_Research_Station",
            IconPath: "/Game/Pioneer/Items/ChamberStations/ResearchStation_02/T_UI_Icon_ChamberStation_ResearchStation_02.T_UI_Icon_ChamberStation_ResearchStation_02",
            BigIconPath: "/Game/Pioneer/Items/ChamberStations/ResearchStation_02/T_UI_Icon_ChamberStation_ResearchStation_02.T_UI_Icon_ChamberStation_ResearchStation_02",
            Flags: 8),
        new ItemsChamberStationsBatch4StationUiDefinition(
            Name: "DA_UIMetaData_ChamberStation_ResearchStation_01",
            DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/ResearchStation_01/DA_UIMetaData_ChamberStation_ResearchStation_01",
            OuterUiMetaDataAsset: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            ItemNameKey: "ID_CHAMBERSTATIONS_RESEARCH_STATION",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_ChamberStations.ST_ItemDescriptions_ChamberStations",
            DescriptionKey: "ID_ITEMDESC_RESEARCHSTATION",
            DescriptionSource: null,
            UpgradeLevel: 1,
            DisplayTags: ImmutableArray.Create("UI.ItemClassification.Category.Generator"),
            TinyIconPath: "/Game/Pioneer/UI/Assets/Crafting/T_UI_Icon_Research_Station.T_UI_Icon_Research_Station",
            IconPath: "/Game/Pioneer/Items/ChamberStations/ResearchStation_01/T_UI_Icon_ChamberStation_ResearchStation_01.T_UI_Icon_ChamberStation_ResearchStation_01",
            BigIconPath: "/Game/Pioneer/Items/ChamberStations/ResearchStation_01/T_UI_Icon_ChamberStation_ResearchStation_01.T_UI_Icon_ChamberStation_ResearchStation_01",
            Flags: 8),
        new ItemsChamberStationsBatch4StationUiDefinition(
            Name: "DA_UIMetaData_ChamberStation_RecycleStation_03",
            DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/RecycleStation_03/DA_UIMetaData_ChamberStation_RecycleStation_03",
            OuterUiMetaDataAsset: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            ItemNameKey: "ID_CHAMBERSTATIONS_RECYCLE_STATION",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_ChamberStations.ST_ItemDescriptions_ChamberStations",
            DescriptionKey: "ID_ITEMDESC_RECYCLESTATION",
            DescriptionSource: null,
            UpgradeLevel: 3,
            DisplayTags: ImmutableArray.Create("UI.ItemClassification.Category.Generator"),
            TinyIconPath: null,
            IconPath: "/Game/Pioneer/Items/ChamberStations/RecycleStation_03/T_UI_Icon_ChamberStation_RecycleStation_03.T_UI_Icon_ChamberStation_RecycleStation_03",
            BigIconPath: "/Game/Pioneer/Items/ChamberStations/RecycleStation_03/T_UI_Icon_ChamberStation_RecycleStation_03.T_UI_Icon_ChamberStation_RecycleStation_03",
            Flags: 1),
        new ItemsChamberStationsBatch4StationUiDefinition(
            Name: "DA_UIMetaData_ChamberStation_RecycleStation_02",
            DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/RecycleStation_02/DA_UIMetaData_ChamberStation_RecycleStation_02",
            OuterUiMetaDataAsset: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            ItemNameKey: "ID_CHAMBERSTATIONS_RECYCLE_STATION",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_ChamberStations.ST_ItemDescriptions_ChamberStations",
            DescriptionKey: "ID_ITEMDESC_RECYCLESTATION",
            DescriptionSource: null,
            UpgradeLevel: 2,
            DisplayTags: ImmutableArray.Create("UI.ItemClassification.Category.Generator"),
            TinyIconPath: null,
            IconPath: "/Game/Pioneer/Items/ChamberStations/RecycleStation_02/T_UI_Icon_ChamberStation_RecycleStation_02.T_UI_Icon_ChamberStation_RecycleStation_02",
            BigIconPath: "/Game/Pioneer/Items/ChamberStations/RecycleStation_02/T_UI_Icon_ChamberStation_RecycleStation_02.T_UI_Icon_ChamberStation_RecycleStation_02",
            Flags: 1),
        new ItemsChamberStationsBatch4StationUiDefinition(
            Name: "DA_UIMetaData_RecycleStation_01",
            DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/RecycleStation_01/DA_UIMetaData_RecycleStation_01",
            OuterUiMetaDataAsset: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            ItemNameKey: "ID_CHAMBERSTATIONS_RECYCLE_STATION",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_ChamberStations.ST_ItemDescriptions_ChamberStations",
            DescriptionKey: "ID_ITEMDESC_RECYCLESTATION",
            DescriptionSource: null,
            UpgradeLevel: 1,
            DisplayTags: ImmutableArray.Create("UI.ItemClassification.Category.Generator"),
            TinyIconPath: null,
            IconPath: "/Game/Pioneer/Items/ChamberStations/RecycleStation_01/T_UI_Icon_RecycleStation_01.T_UI_Icon_RecycleStation_01",
            BigIconPath: "/Game/Pioneer/Items/ChamberStations/RecycleStation_01/T_UI_Icon_RecycleStation_01.T_UI_Icon_RecycleStation_01",
            Flags: 1),
        new ItemsChamberStationsBatch4StationUiDefinition(
            Name: "DA_UIMetaData_ChamberStation_PotionStation_03",
            DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/PotionStation_03/DA_UIMetaData_ChamberStation_PotionStation_03",
            OuterUiMetaDataAsset: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            ItemNameKey: "ID_CHAMBERSTATIONS_MED_STATION",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_ChamberStations.ST_ItemDescriptions_ChamberStations",
            DescriptionKey: "ID_ITEMDESC_MEDSTATION",
            DescriptionSource: null,
            UpgradeLevel: 3,
            DisplayTags: ImmutableArray.Create("UI.ItemClassification.Category.Generator"),
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Utility_Regenerative.T_UI_Utility_Regenerative",
            IconPath: "/Game/Pioneer/Items/ChamberStations/PotionStation_03/T_UI_Icon_ChamberStation_PotionStation_03.T_UI_Icon_ChamberStation_PotionStation_03",
            BigIconPath: "/Game/Pioneer/Items/ChamberStations/PotionStation_03/T_UI_Icon_ChamberStation_PotionStation_03.T_UI_Icon_ChamberStation_PotionStation_03",
            Flags: null)
    );

    /// <summary>All 4 extracted unlock <c>DA_UIMetaData_*Unlock_*</c> definitions in batch 4.</summary>
    public static ImmutableArray<ItemsChamberStationsBatch4UnlockUiDefinition> AllUnlockUi { get; } = ImmutableArray.Create<ItemsChamberStationsBatch4UnlockUiDefinition>(
        new ItemsChamberStationsBatch4UnlockUiDefinition(
            Name: "DA_UIMetaData_ChamberStation_Unlock_RecycleStation_03",
            DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/RecycleStation_03/DA_UIMetaData_ChamberStation_Unlock_RecycleStation_03",
            OuterUiMetaDataAsset: null,
            PersistenceDataAsset: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            UnlockDescriptionKey: "ID_CHAMBERSTATIONS_REQUIRESLEVEL3",
            UnlockDescriptionSource: null),
        new ItemsChamberStationsBatch4UnlockUiDefinition(
            Name: "DA_UIMetaData_ChamberStation_Unlock_RecycleStation_02",
            DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/RecycleStation_02/DA_UIMetaData_ChamberStation_Unlock_RecycleStation_02",
            OuterUiMetaDataAsset: null,
            PersistenceDataAsset: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            UnlockDescriptionKey: "ID_CHAMBERSTATIONS_REQUIRESLEVEL2",
            UnlockDescriptionSource: null),
        new ItemsChamberStationsBatch4UnlockUiDefinition(
            Name: "DA_UIMetaData_Unlock_RecycleStation_01",
            DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/RecycleStation_01/DA_UIMetaData_Unlock_RecycleStation_01",
            OuterUiMetaDataAsset: null,
            PersistenceDataAsset: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            UnlockDescriptionKey: "ID_CHAMBERSTATIONS_REQUIRESRECYCLESTATION",
            UnlockDescriptionSource: null),
        new ItemsChamberStationsBatch4UnlockUiDefinition(
            Name: "DA_UIMetaData_ChamberStation_Unlock_PotionStation_03",
            DataAssetPackage: "/Game/Pioneer/Items/ChamberStations/PotionStation_03/DA_UIMetaData_ChamberStation_Unlock_PotionStation_03",
            OuterUiMetaDataAsset: null,
            PersistenceDataAsset: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            UnlockDescriptionKey: "ID_CHAMBERSTATIONS_REQUIRESLEVEL3",
            UnlockDescriptionSource: null)
    );
}
