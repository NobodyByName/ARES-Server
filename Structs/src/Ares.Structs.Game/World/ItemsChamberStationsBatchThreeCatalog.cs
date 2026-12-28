using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a chamber station asset extracted from
/// <c>/Game/Pioneer/Items/ChamberStations/</c> in batch 3.
/// </summary>
public sealed record ItemChamberStationPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked UI metadata summary for a chamber station asset extracted from
/// <c>/Game/Pioneer/Items/ChamberStations/</c> in batch 3. Undecoded outer <c>UIMetaDataAsset</c>
/// exports, unresolved <c>PersistenceDataAsset</c> references, and empty <c>Source</c> strings
/// are explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemChamberStationUiMetaDataDefinition(
    string PackagePath,
    string AssetName,
    string GameplayExportName,
    string GeneratorExportName,
    string? OuterPayload,
    string? PersistenceDataAsset,
    string ItemNameNamespace,
    string ItemNameKey,
    string? ItemNameSource,
    string DescriptionNamespace,
    string DescriptionKey,
    string? DescriptionSource,
    int UpgradeLevel,
    ImmutableArray<string> DisplayTags,
    string TinyIconPath,
    string IconPath,
    string BigIconPath);

/// <summary>
/// Verified cooked unlock UI metadata summary for a chamber station asset extracted from
/// <c>/Game/Pioneer/Items/ChamberStations/</c> in batch 3. Undecoded outer <c>UIMetaDataAsset</c>
/// exports, unresolved <c>PersistenceDataAsset</c> references, and empty <c>Source</c> strings
/// are explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemChamberStationUnlockUiMetaDataDefinition(
    string PackagePath,
    string AssetName,
    string UnlockExportName,
    string? OuterPayload,
    string? PersistenceDataAsset,
    string UnlockDescriptionNamespace,
    string UnlockDescriptionKey,
    string? UnlockDescriptionSource);

/// <summary>
/// Verified chamber station item definitions (batch 3) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 43 exports under <c>/Game/Pioneer/Items/ChamberStations/</c>
/// (13 <c>DA_Persistence_*</c>, 6 <c>DA_UIMetaData_*</c>, 6 <c>DA_UIMetaData_Unlock_*</c>).
/// </summary>
public static class ItemsChamberStationsBatchThreeCatalog
{
    /// <summary>All thirteen extracted <c>DA_Persistence_*</c> definitions in batch 3.</summary>
    public static ImmutableArray<ItemChamberStationPersistenceDefinition> PersistenceAssets { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_02/DA_Persistence_ChamberStation_ExplosiveBench_02",
            AssetName: "DA_Persistence_ChamberStation_ExplosiveBench_02",
            IdentifierTag: "Online.Item.ChamberStation.ExplosiveBench_02",
            AssetId: -44778840),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_03/DA_Persistence_ChamberStation_ExplosiveBench_03",
            AssetName: "DA_Persistence_ChamberStation_ExplosiveBench_03",
            IdentifierTag: "Online.Item.ChamberStation.ExplosiveBench_03",
            AssetId: -815789211),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_04/DA_Persistence_ChamberStation_ExplosiveBench_04",
            AssetName: "DA_Persistence_ChamberStation_ExplosiveBench_04",
            IdentifierTag: "Online.Item.ChamberStation.ExplosiveBench_04",
            AssetId: -413662449),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_05/DA_Persistence_ChamberStation_ExplosiveBench_05",
            AssetName: "DA_Persistence_ChamberStation_ExplosiveBench_05",
            IdentifierTag: "Online.Item.ChamberStation.ExplosiveBench_05",
            AssetId: -906126206),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/GrowthStation_01/DA_Persistence_GrowthStation_01",
            AssetName: "DA_Persistence_GrowthStation_01",
            IdentifierTag: "Online.Item.ChamberStation.GrowthStation_01",
            AssetId: 2022730250),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/GrowthStation_02/DA_Persistence_ChamberStation_GrowthStation_02",
            AssetName: "DA_Persistence_ChamberStation_GrowthStation_02",
            IdentifierTag: "Online.Item.ChamberStation.GrowthStation_02",
            AssetId: 182554669),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/GrowthStation_03/DA_Persistence_ChamberStation_GrowthStation_03",
            AssetName: "DA_Persistence_ChamberStation_GrowthStation_03",
            IdentifierTag: "Online.Item.ChamberStation.GrowthStation_03",
            AssetId: 1225136910),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ItemBench_01/DA_Persistence_ItemBench_01",
            AssetName: "DA_Persistence_ItemBench_01",
            IdentifierTag: "Online.Item.ChamberStation.ItemBench01",
            AssetId: 1140794731),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ItemBench_02/DA_Persistence_ItemBench_02",
            AssetName: "DA_Persistence_ItemBench_02",
            IdentifierTag: "Online.Item.ChamberStation.ItemBench02",
            AssetId: 1553081706),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ItemBench_03/DA_Persistence_ItemBench_03",
            AssetName: "DA_Persistence_ItemBench_03",
            IdentifierTag: "Online.Item.ChamberStation.ItemBench03",
            AssetId: 1160802326),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ItemBench_04/DA_Persistence_ItemBench_04",
            AssetName: "DA_Persistence_ItemBench_04",
            IdentifierTag: "Online.Item.ChamberStation.ItemBench04",
            AssetId: 48790341),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ItemBench_05/DA_Persistence_ChamberStation_ItemBench_05",
            AssetName: "DA_Persistence_ChamberStation_ItemBench_05",
            IdentifierTag: "Online.Item.ChamberStation.ItemBench_05",
            AssetId: -835085895),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ModBench_01/DA_Persistence_ModBench_01",
            AssetName: "DA_Persistence_ModBench_01",
            IdentifierTag: "Online.Item.ChamberStation.ModBench01",
            AssetId: 834574044),
    ];

    /// <summary>All six extracted <c>DA_UIMetaData_*</c> definitions in batch 3.</summary>
    public static ImmutableArray<ItemChamberStationUiMetaDataDefinition> UiMetaDataAssets { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_01/DA_UIMetaData_ExplosiveBench_01",
            AssetName: "DA_UIMetaData_ExplosiveBench_01",
            GameplayExportName: "UIGameplayItemMetaDataItem_3",
            GeneratorExportName: "UIGeneratorItemMetaDataItem_1",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            ItemNameKey: "ID_CHAMBERSTATIONS_EXPLOSIVES_BENCH",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_ChamberStations.ST_ItemDescriptions_ChamberStations",
            DescriptionKey: "ID_ITEMDESC_EXPLOSIVEBENCH",
            DescriptionSource: null,
            UpgradeLevel: 1,
            DisplayTags: ["UI.ItemClassification.Category.Generator"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Utility_Grenade.T_UI_Utility_Grenade",
            IconPath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_01/T_UI_Icon_ExplosiveBench_01.T_UI_Icon_ExplosiveBench_01",
            BigIconPath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_01/T_UI_Icon_ExplosiveBench_01.T_UI_Icon_ExplosiveBench_01"),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_02/DA_UIMetaData_ChamberStation_ExplosiveBench_02",
            AssetName: "DA_UIMetaData_ChamberStation_ExplosiveBench_02",
            GameplayExportName: "UIGameplayItemMetaDataItem_0",
            GeneratorExportName: "UIGeneratorItemMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            ItemNameKey: "ID_CHAMBERSTATIONS_EXPLOSIVES_BENCH",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_ChamberStations.ST_ItemDescriptions_ChamberStations",
            DescriptionKey: "ID_ITEMDESC_EXPLOSIVEBENCH",
            DescriptionSource: null,
            UpgradeLevel: 2,
            DisplayTags: ["UI.ItemClassification.Category.Generator"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Utility_Grenade.T_UI_Utility_Grenade",
            IconPath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_02/T_UI_Icon_ChamberStation_ExplosiveBench_02.T_UI_Icon_ChamberStation_ExplosiveBench_02",
            BigIconPath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_02/T_UI_Icon_ChamberStation_ExplosiveBench_02.T_UI_Icon_ChamberStation_ExplosiveBench_02"),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_03/DA_UIMetaData_ChamberStation_ExplosiveBench_03",
            AssetName: "DA_UIMetaData_ChamberStation_ExplosiveBench_03",
            GameplayExportName: "UIGameplayItemMetaDataItem_0",
            GeneratorExportName: "UIGeneratorItemMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            ItemNameKey: "ID_CHAMBERSTATIONS_EXPLOSIVES_BENCH",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_ChamberStations.ST_ItemDescriptions_ChamberStations",
            DescriptionKey: "ID_ITEMDESC_EXPLOSIVEBENCH",
            DescriptionSource: null,
            UpgradeLevel: 3,
            DisplayTags: ["UI.ItemClassification.Category.Generator"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Utility_Grenade.T_UI_Utility_Grenade",
            IconPath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_03/T_UI_Icon_ChamberStation_ExplosiveBench_03.T_UI_Icon_ChamberStation_ExplosiveBench_03",
            BigIconPath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_03/T_UI_Icon_ChamberStation_ExplosiveBench_03.T_UI_Icon_ChamberStation_ExplosiveBench_03"),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ItemBench_01/DA_UIMetaData_ItemBench_01",
            AssetName: "DA_UIMetaData_ItemBench_01",
            GameplayExportName: "UIGameplayItemMetaDataItem_3",
            GeneratorExportName: "UIGeneratorItemMetaDataItem_1",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            ItemNameKey: "ID_CHAMBERSTATIONS_UTILITY_BENCH",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_ChamberStations.ST_ItemDescriptions_ChamberStations",
            DescriptionKey: "ID_ITEMDESC_UTILITYBENCH",
            DescriptionSource: null,
            UpgradeLevel: 1,
            DisplayTags: ["UI.ItemClassification.Category.Generator"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Utility_Tool.T_UI_Utility_Tool",
            IconPath: "/Game/Pioneer/Items/ChamberStations/ItemBench_01/T_UI_Icon_ItemBench_01.T_UI_Icon_ItemBench_01",
            BigIconPath: "/Game/Pioneer/Items/ChamberStations/ItemBench_01/T_UI_Icon_ItemBench_01.T_UI_Icon_ItemBench_01"),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ItemBench_02/DA_UIMetaData_ItemBench_02",
            AssetName: "DA_UIMetaData_ItemBench_02",
            GameplayExportName: "UIGameplayItemMetaDataItem_3",
            GeneratorExportName: "UIGeneratorItemMetaDataItem_1",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            ItemNameKey: "ID_CHAMBERSTATIONS_UTILITY_BENCH",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_ChamberStations.ST_ItemDescriptions_ChamberStations",
            DescriptionKey: "ID_ITEMDESC_UTILITYBENCH",
            DescriptionSource: null,
            UpgradeLevel: 2,
            DisplayTags: ["UI.ItemClassification.Category.Generator"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Utility_Tool.T_UI_Utility_Tool",
            IconPath: "/Game/Pioneer/Items/ChamberStations/ItemBench_02/T_UI_Icon_ItemBench_02.T_UI_Icon_ItemBench_02",
            BigIconPath: "/Game/Pioneer/Items/ChamberStations/ItemBench_02/T_UI_Icon_ItemBench_02.T_UI_Icon_ItemBench_02"),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ItemBench_03/DA_UIMetaData_ItemBench_03",
            AssetName: "DA_UIMetaData_ItemBench_03",
            GameplayExportName: "UIGameplayItemMetaDataItem_3",
            GeneratorExportName: "UIGeneratorItemMetaDataItem_1",
            OuterPayload: null,
            PersistenceDataAsset: null,
            ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            ItemNameKey: "ID_CHAMBERSTATIONS_UTILITY_BENCH",
            ItemNameSource: null,
            DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_ChamberStations.ST_ItemDescriptions_ChamberStations",
            DescriptionKey: "ID_ITEMDESC_UTILITYBENCH",
            DescriptionSource: null,
            UpgradeLevel: 3,
            DisplayTags: ["UI.ItemClassification.Category.Generator"],
            TinyIconPath: "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Utility_Tool.T_UI_Utility_Tool",
            IconPath: "/Game/Pioneer/Items/ChamberStations/ItemBench_03/T_UI_Icon_ItemBench_03.T_UI_Icon_ItemBench_03",
            BigIconPath: "/Game/Pioneer/Items/ChamberStations/ItemBench_03/T_UI_Icon_ItemBench_03.T_UI_Icon_ItemBench_03"),
    ];

    /// <summary>All six extracted <c>DA_UIMetaData_Unlock_*</c> definitions in batch 3.</summary>
    public static ImmutableArray<ItemChamberStationUnlockUiMetaDataDefinition> UnlockUiMetaDataAssets { get; } = [
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_01/DA_UIMetaData_Unlock_ExplosiveBench_01",
            AssetName: "DA_UIMetaData_Unlock_ExplosiveBench_01",
            UnlockExportName: "UIUnlockMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            UnlockDescriptionKey: "ID_CHAMBERSTATIONS_REQUIRESEXPLOSIVESBENCH",
            UnlockDescriptionSource: null),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_02/DA_UIMetaData_Unlock_ChamberStation_ExplosiveBench_02",
            AssetName: "DA_UIMetaData_Unlock_ChamberStation_ExplosiveBench_02",
            UnlockExportName: "UIUnlockMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            UnlockDescriptionKey: "ID_CHAMBERSTATIONS_REQUIRESLEVEL2",
            UnlockDescriptionSource: null),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ExplosiveBench_03/DA_UIMetaData_Unlock_ChamberStation_ExplosiveBench_03",
            AssetName: "DA_UIMetaData_Unlock_ChamberStation_ExplosiveBench_03",
            UnlockExportName: "UIUnlockMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            UnlockDescriptionKey: "ID_CHAMBERSTATIONS_REQUIRESLEVEL3",
            UnlockDescriptionSource: null),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ItemBench_01/DA_UIMetaData_Unlock_ItemBench_01",
            AssetName: "DA_UIMetaData_Unlock_ItemBench_01",
            UnlockExportName: "UIUnlockMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            UnlockDescriptionKey: "ID_CHAMBERSTATIONS_REQUIRESUTILITYBENCH",
            UnlockDescriptionSource: null),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ItemBench_02/DA_UIMetaData_Unlock_ItemBench_02",
            AssetName: "DA_UIMetaData_Unlock_ItemBench_02",
            UnlockExportName: "UIUnlockMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            UnlockDescriptionKey: "ID_CHAMBERSTATIONS_REQUIRESLEVEL2",
            UnlockDescriptionSource: null),
        new(
            PackagePath: "/Game/Pioneer/Items/ChamberStations/ItemBench_03/DA_UIMetaData_Unlock_ItemBench_03",
            AssetName: "DA_UIMetaData_Unlock_ItemBench_03",
            UnlockExportName: "UIUnlockMetaDataItem_0",
            OuterPayload: null,
            PersistenceDataAsset: null,
            UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations",
            UnlockDescriptionKey: "ID_CHAMBERSTATIONS_REQUIRESLEVEL3",
            UnlockDescriptionSource: null),
    ];
}
