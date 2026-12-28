namespace Ares.Structs.Game.Items;

public sealed record SalvageItemPersistenceBatch2Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public sealed record SalvageItemUiMetaDataBatch2Entry(
    string PackageName,
    string AssetPath,
    string? PersistenceDataAssetPath,
    string? ItemNameNamespace,
    string? ItemNameKey,
    string? DescriptionNamespace,
    string? DescriptionKey,
    int? QualityLevel,
    string? IconPath,
    string? BigIconPath,
    string OuterDecodeError);

public static class ItemsSalvageBatch2Catalog
{
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    public static SalvageItemPersistenceBatch2Entry PersistenceAscensionMaterial1 { get; } = new(
        PackageName: "DA_Persistence_Salvage_AscensionMaterial1",
        AssetPath: "/Game/Pioneer/Items/Salvage/AscensionMaterial1/DA_Persistence_Salvage_AscensionMaterial1",
        IdentifierTag: "Online.Item.Salvage.AscensionMaterial1",
        AssetId: -262336922);

    public static SalvageItemUiMetaDataBatch2Entry UiMetaDataAscensionMaterial1 { get; } = new(
        PackageName: "DA_UIMetaData_Salvage_AscensionMaterial1",
        AssetPath: "/Game/Pioneer/Items/Salvage/AscensionMaterial1/DA_UIMetaData_Salvage_AscensionMaterial1",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames",
        ItemNameKey: "ID_ITEMNAMES_ASCENSIONMATERIAL1",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESC_ASCENDEDSALVAGE",
        QualityLevel: 4,
        IconPath: "/Game/Pioneer/Items/Salvage/AscensionMaterial1/T_UI_Icon_Salvage_AscensionMaterial1.T_UI_Icon_Salvage_AscensionMaterial1",
        BigIconPath: "/Game/Pioneer/Items/Salvage/AscensionMaterial1/T_UI_Icon_Salvage_AscensionMaterial1.T_UI_Icon_Salvage_AscensionMaterial1",
        OuterDecodeError: UiMetaDataError);

    public static SalvageItemPersistenceBatch2Entry PersistenceAscensionMaterial2 { get; } = new(
        PackageName: "DA_Persistence_Salvage_AscensionMaterial2",
        AssetPath: "/Game/Pioneer/Items/Salvage/AscensionMaterial2/DA_Persistence_Salvage_AscensionMaterial2",
        IdentifierTag: "Online.Item.Salvage.AscensionMaterial2",
        AssetId: -2006529502);

    public static SalvageItemUiMetaDataBatch2Entry UiMetaDataAscensionMaterial2 { get; } = new(
        PackageName: "DA_UIMetaData_Salvage_AscensionMaterial2",
        AssetPath: "/Game/Pioneer/Items/Salvage/AscensionMaterial2/DA_UIMetaData_Salvage_AscensionMaterial2",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames",
        ItemNameKey: "ID_ITEMNAMES_ASCENSIONMATERIAL2",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESC_ASCENDEDSALVAGE",
        QualityLevel: 4,
        IconPath: "/Game/Pioneer/Items/Salvage/AscensionMaterial2/T_UI_Icon_Salvage_AscensionMaterial2.T_UI_Icon_Salvage_AscensionMaterial2",
        BigIconPath: "/Game/Pioneer/Items/Salvage/AscensionMaterial2/T_UI_Icon_Salvage_AscensionMaterial2.T_UI_Icon_Salvage_AscensionMaterial2",
        OuterDecodeError: UiMetaDataError);

    public static SalvageItemPersistenceBatch2Entry PersistenceAscensionMaterial3 { get; } = new(
        PackageName: "DA_Persistence_Salvage_AscensionMaterial3",
        AssetPath: "/Game/Pioneer/Items/Salvage/AscensionMaterial3/DA_Persistence_Salvage_AscensionMaterial3",
        IdentifierTag: "Online.Item.Salvage.AscensionMaterial3",
        AssetId: 2101826983);

    public static SalvageItemUiMetaDataBatch2Entry UiMetaDataAscensionMaterial3 { get; } = new(
        PackageName: "DA_UIMetaData_Salvage_AscensionMaterial3",
        AssetPath: "/Game/Pioneer/Items/Salvage/AscensionMaterial3/DA_UIMetaData_Salvage_AscensionMaterial3",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames",
        ItemNameKey: "ID_ITEMNAMES_ASCENSIONMATERIAL3",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESC_ASCENDEDSALVAGE",
        QualityLevel: 4,
        IconPath: "/Game/Pioneer/Items/Salvage/AscensionMaterial3/T_UI_Icon_Salvage_AscensionMaterial3.T_UI_Icon_Salvage_AscensionMaterial3",
        BigIconPath: "/Game/Pioneer/Items/Salvage/AscensionMaterial3/T_UI_Icon_Salvage_AscensionMaterial3.T_UI_Icon_Salvage_AscensionMaterial3",
        OuterDecodeError: UiMetaDataError);

    public static SalvageItemPersistenceBatch2Entry PersistenceAscensionMaterial4 { get; } = new(
        PackageName: "DA_Persistence_Salvage_AscensionMaterial4",
        AssetPath: "/Game/Pioneer/Items/Salvage/AscensionMaterial4/DA_Persistence_Salvage_AscensionMaterial4",
        IdentifierTag: "Online.Item.Salvage.AscensionMaterial4",
        AssetId: 1252047436);

    public static SalvageItemUiMetaDataBatch2Entry UiMetaDataAscensionMaterial4 { get; } = new(
        PackageName: "DA_UIMetaData_Salvage_AscensionMaterial4",
        AssetPath: "/Game/Pioneer/Items/Salvage/AscensionMaterial4/DA_UIMetaData_Salvage_AscensionMaterial4",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames",
        ItemNameKey: "ID_ITEMNAMES_ASCENSIONMATERIAL4",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESC_ASCENDEDSALVAGE",
        QualityLevel: 4,
        IconPath: "/Game/Pioneer/Items/Salvage/AscensionMaterial4/T_UI_Icon_Salvage_AscensionMaterial4.T_UI_Icon_Salvage_AscensionMaterial4",
        BigIconPath: "/Game/Pioneer/Items/Salvage/AscensionMaterial4/T_UI_Icon_Salvage_AscensionMaterial4.T_UI_Icon_Salvage_AscensionMaterial4",
        OuterDecodeError: UiMetaDataError);

    public static SalvageItemPersistenceBatch2Entry PersistenceBaton01 { get; } = new(
        PackageName: "DA_Persistence_Salvage_Baton_01",
        AssetPath: "/Game/Pioneer/Items/Salvage/Baton_01/DA_Persistence_Salvage_Baton_01",
        IdentifierTag: "Online.Item.Salvage.Baton_01",
        AssetId: 827960562);

    public static SalvageItemUiMetaDataBatch2Entry UiMetaDataBaton01 { get; } = new(
        PackageName: "DA_UIMetaData_Salvage_Baton_01",
        AssetPath: "/Game/Pioneer/Items/Salvage/Baton_01/DA_UIMetaData_Salvage_Baton_01",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames",
        ItemNameKey: "ID_ITEMNAMES_BROKEN_BATON",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESC_RECYCLINGBROAD",
        QualityLevel: 2,
        IconPath: "/Game/Pioneer/Items/Salvage/Baton_01/T_UI_Icon_Salvage_Baton_01.T_UI_Icon_Salvage_Baton_01",
        BigIconPath: "/Game/Pioneer/Items/Salvage/Baton_01/T_UI_Icon_Salvage_Baton_01.T_UI_Icon_Salvage_Baton_01",
        OuterDecodeError: UiMetaDataError);

    public static SalvageItemPersistenceBatch2Entry PersistenceBattery { get; } = new(
        PackageName: "DA_Persistence_Salvage_Battery",
        AssetPath: "/Game/Pioneer/Items/Salvage/Battery/DA_Persistence_Salvage_Battery",
        IdentifierTag: "Online.Item.Salvage.Battery",
        AssetId: 1039185396);

    public static SalvageItemUiMetaDataBatch2Entry UiMetaDataBattery { get; } = new(
        PackageName: "DA_UIMetaData_Salvage_Battery",
        AssetPath: "/Game/Pioneer/Items/Salvage/Battery/DA_UIMetaData_Salvage_Battery",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames",
        ItemNameKey: "ID_ITEMNAMES_BATTERY",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESC_CRAFTINGBROADRECYCLINGSCRAP",
        QualityLevel: 2,
        IconPath: "/Game/Pioneer/Items/Salvage/Battery/T_UI_Icon_Salvage_Battery.T_UI_Icon_Salvage_Battery",
        BigIconPath: "/Game/Pioneer/Items/Salvage/Battery/T_UI_Icon_Salvage_Battery.T_UI_Icon_Salvage_Battery",
        OuterDecodeError: UiMetaDataError);

    public static SalvageItemPersistenceBatch2Entry PersistenceBellows { get; } = new(
        PackageName: "DA_Persistence_Salvage_Bellows",
        AssetPath: "/Game/Pioneer/Items/Salvage/Bellows/DA_Persistence_Salvage_Bellows",
        IdentifierTag: "Online.Item.Salvage.Bellows",
        AssetId: 1328830526);

    public static SalvageItemPersistenceBatch2Entry PersistenceBicyclePump01 { get; } = new(
        PackageName: "DA_Persistence_Salvage_BicyclePump_01",
        AssetPath: "/Game/Pioneer/Items/Salvage/BicyclePump_01/DA_Persistence_Salvage_BicyclePump_01",
        IdentifierTag: "Online.Item.Salvage.BicyclePump_01",
        AssetId: 313938846);

    public static SalvageItemUiMetaDataBatch2Entry UiMetaDataBicyclePump01 { get; } = new(
        PackageName: "DA_UIMetaData_Salvage_BicyclePump_01",
        AssetPath: "/Game/Pioneer/Items/Salvage/BicyclePump_01/DA_UIMetaData_Salvage_BicyclePump_01",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames",
        ItemNameKey: "ID_ITEMNAMES_BICYCLE_PUMP",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESC_RECYCLINGBROAD",
        QualityLevel: 3,
        IconPath: "/Game/Pioneer/Items/Salvage/BicyclePump_01/T_UI_Icon_Salvage_BicyclePump_01.T_UI_Icon_Salvage_BicyclePump_01",
        BigIconPath: "/Game/Pioneer/Items/Salvage/BicyclePump_01/T_UI_Icon_Salvage_BicyclePump_01.T_UI_Icon_Salvage_BicyclePump_01",
        OuterDecodeError: UiMetaDataError);

    public static SalvageItemPersistenceBatch2Entry PersistenceBlizzardKeyItem { get; } = new(
        PackageName: "DA_Persistence_Salvage_BlizzardKeyItem",
        AssetPath: "/Game/Pioneer/Items/Salvage/BlizzardKeyItem/DA_Persistence_Salvage_BlizzardKeyItem",
        IdentifierTag: "Online.Item.Salvage.BlizzardKeyItem",
        AssetId: 2017961443);

    public static SalvageItemUiMetaDataBatch2Entry UiMetaDataBlizzardKeyItem { get; } = new(
        PackageName: "DA_UIMetaData_Salvage_BlizzardKeyItem",
        AssetPath: "/Game/Pioneer/Items/Salvage/BlizzardKeyItem/DA_UIMetaData_Salvage_BlizzardKeyItem",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames",
        ItemNameKey: "ID_ITEMNAMES_BLIZZARD_KEY_ITEM",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions",
        DescriptionKey: "ID_ITEMDESC_BLIZZARD_KEY_ITEM",
        QualityLevel: 3,
        IconPath: "/Game/Pioneer/Items/Salvage/BlizzardKeyItem/T_UI_Icon_Salvage_BlizzardKeyItem.T_UI_Icon_Salvage_BlizzardKeyItem",
        BigIconPath: "/Game/Pioneer/Items/Salvage/BlizzardKeyItem/T_UI_Icon_Salvage_BlizzardKeyItem.T_UI_Icon_Salvage_BlizzardKeyItem",
        OuterDecodeError: UiMetaDataError);

    public static SalvageItemPersistenceBatch2Entry PersistenceBlizzardKeyItemExpired { get; } = new(
        PackageName: "DA_Persistence_Salvage_BlizzardKeyItem_Expired",
        AssetPath: "/Game/Pioneer/Items/Salvage/BlizzardKeyItem_Expired/DA_Persistence_Salvage_BlizzardKeyItem_Expired",
        IdentifierTag: "Online.Item.Salvage.BlizzardKeyItem_Expired",
        AssetId: 1901959635);

    public static SalvageItemUiMetaDataBatch2Entry UiMetaDataBlizzardKeyItemExpired { get; } = new(
        PackageName: "DA_UIMetaData_Salvage_BlizzardKeyItem_Expired",
        AssetPath: "/Game/Pioneer/Items/Salvage/BlizzardKeyItem_Expired/DA_UIMetaData_Salvage_BlizzardKeyItem_Expired",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames",
        ItemNameKey: "ID_ITEMNAMES_BLIZZARD_KEY_ITEM_EXPIRED",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions",
        DescriptionKey: "ID_ITEMDESC_EXPIRED_BLIZZARD_KEY_ITEM",
        QualityLevel: null,
        IconPath: "/Game/Pioneer/Items/Salvage/BlizzardKeyItem_Expired/T_UI_Icon_Salvage_BlizzardKeyItem_Expired.T_UI_Icon_Salvage_BlizzardKeyItem_Expired",
        BigIconPath: "/Game/Pioneer/Items/Salvage/BlizzardKeyItem_Expired/T_UI_Icon_Salvage_BlizzardKeyItem_Expired.T_UI_Icon_Salvage_BlizzardKeyItem_Expired",
        OuterDecodeError: UiMetaDataError);

    public static SalvageItemPersistenceBatch2Entry PersistenceBlueGateUtilityKey1 { get; } = new(
        PackageName: "DA_Persistence_Salvage_BlueGateUtilityKey1",
        AssetPath: "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey1/DA_Persistence_Salvage_BlueGateUtilityKey1",
        IdentifierTag: "Online.Item.Salvage.BlueGateUtilityKey1",
        AssetId: 2129769166);

    public static SalvageItemUiMetaDataBatch2Entry UiMetaDataBlueGateUtilityKey1 { get; } = new(
        PackageName: "DA_UIMetaData_Salvage_BlueGateUtilityKey1",
        AssetPath: "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey1/DA_UIMetaData_Salvage_BlueGateUtilityKey1",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames",
        ItemNameKey: "ID_ITEMNAMES_BLUE_GATE_CONFISCATION_ROOM_KEY",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions",
        DescriptionKey: "ID_ITEMDESC_BLUEGATEKEY1",
        QualityLevel: 4,
        IconPath: "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey1/T_UI_Icon_Salvage_BlueGateUtilityKey1.T_UI_Icon_Salvage_BlueGateUtilityKey1",
        BigIconPath: "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey1/T_UI_Icon_Salvage_BlueGateUtilityKey1.T_UI_Icon_Salvage_BlueGateUtilityKey1",
        OuterDecodeError: UiMetaDataError);

    public static SalvageItemPersistenceBatch2Entry PersistenceBlueGateUtilityKey2 { get; } = new(
        PackageName: "DA_Persistence_Salvage_BlueGateUtilityKey2",
        AssetPath: "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey2/DA_Persistence_Salvage_BlueGateUtilityKey2",
        IdentifierTag: "Online.Item.Salvage.BlueGateUtilityKey2",
        AssetId: 2133595346);

    public static SalvageItemUiMetaDataBatch2Entry UiMetaDataBlueGateUtilityKey2 { get; } = new(
        PackageName: "DA_UIMetaData_Salvage_BlueGateUtilityKey2",
        AssetPath: "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey2/DA_UIMetaData_Salvage_BlueGateUtilityKey2",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames",
        ItemNameKey: "ID_ITEMNAMES_BLUE_GATE_COMMS_TOWER_OFFICE_KEY",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions",
        DescriptionKey: "ID_ITEMDESC_BLUEGATEKEY2",
        QualityLevel: 3,
        IconPath: "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey2/T_UI_Icon_Salvage_BlueGateUtilityKey2.T_UI_Icon_Salvage_BlueGateUtilityKey2",
        BigIconPath: "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey2/T_UI_Icon_Salvage_BlueGateUtilityKey2.T_UI_Icon_Salvage_BlueGateUtilityKey2",
        OuterDecodeError: UiMetaDataError);

    public static SalvageItemPersistenceBatch2Entry PersistenceBlueGateUtilityKey3 { get; } = new(
        PackageName: "DA_Persistence_Salvage_BlueGateUtilityKey3",
        AssetPath: "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey3/DA_Persistence_Salvage_BlueGateUtilityKey3",
        IdentifierTag: "Online.Item.Salvage.BlueGateUtilityKey3",
        AssetId: -844032381);

    public static SalvageItemUiMetaDataBatch2Entry UiMetaDataBlueGateUtilityKey3 { get; } = new(
        PackageName: "DA_UIMetaData_Salvage_BlueGateUtilityKey3",
        AssetPath: "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey3/DA_UIMetaData_Salvage_BlueGateUtilityKey3",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames",
        ItemNameKey: "ID_ITEMNAMES_BLUE_GATE_VILLAGE_KEY",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions",
        DescriptionKey: "ID_ITEMDESC_BLUEGATEKEY3",
        QualityLevel: 2,
        IconPath: "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey3/T_UI_Icon_Salvage_BlueGateUtilityKey3.T_UI_Icon_Salvage_BlueGateUtilityKey3",
        BigIconPath: "/Game/Pioneer/Items/Salvage/BlueGateUtilityKey3/T_UI_Icon_Salvage_BlueGateUtilityKey3.T_UI_Icon_Salvage_BlueGateUtilityKey3",
        OuterDecodeError: UiMetaDataError);

    public static IReadOnlyList<SalvageItemPersistenceBatch2Entry> PersistenceEntries { get; } =
    [
        PersistenceAscensionMaterial1,
        PersistenceAscensionMaterial2,
        PersistenceAscensionMaterial3,
        PersistenceAscensionMaterial4,
        PersistenceBaton01,
        PersistenceBattery,
        PersistenceBellows,
        PersistenceBicyclePump01,
        PersistenceBlizzardKeyItem,
        PersistenceBlizzardKeyItemExpired,
        PersistenceBlueGateUtilityKey1,
        PersistenceBlueGateUtilityKey2,
        PersistenceBlueGateUtilityKey3,
    ];

    public static IReadOnlyList<SalvageItemUiMetaDataBatch2Entry> UiMetaDataEntries { get; } =
    [
        UiMetaDataAscensionMaterial1,
        UiMetaDataAscensionMaterial2,
        UiMetaDataAscensionMaterial3,
        UiMetaDataAscensionMaterial4,
        UiMetaDataBaton01,
        UiMetaDataBattery,
        UiMetaDataBicyclePump01,
        UiMetaDataBlizzardKeyItem,
        UiMetaDataBlizzardKeyItemExpired,
        UiMetaDataBlueGateUtilityKey1,
        UiMetaDataBlueGateUtilityKey2,
        UiMetaDataBlueGateUtilityKey3,
    ];
}
