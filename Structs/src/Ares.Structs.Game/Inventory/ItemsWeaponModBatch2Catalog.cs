namespace Ares.Structs.Game.Inventory;

public sealed record WeaponModPersistenceBatch2Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public sealed record WeaponModUiMetaDataBatch2Entry(
    string PackageName,
    string AssetPath,
    string? PersistenceDataAssetPath,
    string ItemNameNamespace,
    string ItemNameKey,
    string DescriptionNamespace,
    string DescriptionKey,
    int QualityLevel,
    string? IconPath,
    string? BigIconPath,
    int EffectCount,
    string OuterDecodeError);

public sealed record WeaponModVisualBatch2Entry(
    string PackageName,
    string AssetPath);

public static class ItemsWeaponModBatch2Catalog
{
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    public static WeaponModVisualBatch2Entry VisualUnderBarrelVerticalGrip03 { get; } = new(
        PackageName: "DA_Visual_WeaponMod_UnderBarrel_VerticalGrip_03",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_03/DA_Visual_WeaponMod_UnderBarrel_VerticalGrip_03");

    public static WeaponModUiMetaDataBatch2Entry UiMetaDataUnderBarrelVerticalGrip03 { get; } = new(
        PackageName: "DA_UIMetaData_WeaponMod_UnderBarrel_VerticalGrip_03",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_03/DA_UIMetaData_WeaponMod_UnderBarrel_VerticalGrip_03",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_FirearmMods.ST_ItemNames_FirearmMods",
        ItemNameKey: "ID_ITEMNAMES_FIREARMMODS_VERTICAL_GRIP_III",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_FirearmMods.ST_ItemDescriptions_FirearmMods",
        DescriptionKey: "ID_ITEMDESC_UNDERBARREL_VERTICALGRIP_03",
        QualityLevel: 3,
        IconPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_03/T_UI_Icon_WeaponMod_UnderBarrel_VerticalGrip_03.T_UI_Icon_WeaponMod_UnderBarrel_VerticalGrip_03",
        BigIconPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_03/T_UI_Icon_WeaponMod_UnderBarrel_VerticalGrip_03.T_UI_Icon_WeaponMod_UnderBarrel_VerticalGrip_03",
        EffectCount: 2,
        OuterDecodeError: UiMetaDataError);

    public static WeaponModPersistenceBatch2Entry PersistenceUnderBarrelVerticalGrip03 { get; } = new(
        PackageName: "DA_Persistence_WeaponMod_UnderBarrel_VerticalGrip_03",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_03/DA_Persistence_WeaponMod_UnderBarrel_VerticalGrip_03",
        IdentifierTag: "Online.Item.WeaponMod.UnderBarrel_VerticalGrip_03",
        AssetId: -1074924798);

    public static WeaponModVisualBatch2Entry VisualUnderBarrelVerticalGrip02 { get; } = new(
        PackageName: "DA_Visual_WeaponMod_UnderBarrel_VerticalGrip_02",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_02/DA_Visual_WeaponMod_UnderBarrel_VerticalGrip_02");

    public static WeaponModUiMetaDataBatch2Entry UiMetaDataUnderBarrelVerticalGrip02 { get; } = new(
        PackageName: "DA_UIMetaData_WeaponMod_UnderBarrel_VerticalGrip_02",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_02/DA_UIMetaData_WeaponMod_UnderBarrel_VerticalGrip_02",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_FirearmMods.ST_ItemNames_FirearmMods",
        ItemNameKey: "ID_ITEMNAMES_FIREARMMODS_VERTICAL_GRIP_II",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_FirearmMods.ST_ItemDescriptions_FirearmMods",
        DescriptionKey: "ID_ITEMDESC_UNDERBARREL_VERTICALGRIP_02",
        QualityLevel: 2,
        IconPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_02/T_UI_Icon_WeaponMod_UnderBarrel_VerticalGrip_02.T_UI_Icon_WeaponMod_UnderBarrel_VerticalGrip_02",
        BigIconPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_02/T_UI_Icon_WeaponMod_UnderBarrel_VerticalGrip_02.T_UI_Icon_WeaponMod_UnderBarrel_VerticalGrip_02",
        EffectCount: 1,
        OuterDecodeError: UiMetaDataError);

    public static WeaponModPersistenceBatch2Entry PersistenceUnderBarrelVerticalGrip02 { get; } = new(
        PackageName: "DA_Persistence_WeaponMod_UnderBarrel_VerticalGrip_02",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_02/DA_Persistence_WeaponMod_UnderBarrel_VerticalGrip_02",
        IdentifierTag: "Online.Item.WeaponMod.UnderBarrel_VerticalGrip_02",
        AssetId: -295158634);

    public static WeaponModVisualBatch2Entry VisualUnderBarrelVerticalGrip01 { get; } = new(
        PackageName: "DA_Visual_WeaponMod_UnderBarrel_VerticalGrip_01",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_01/DA_Visual_WeaponMod_UnderBarrel_VerticalGrip_01");

    public static WeaponModUiMetaDataBatch2Entry UiMetaDataUnderBarrelVerticalGrip01 { get; } = new(
        PackageName: "DA_UIMetaData_WeaponMod_UnderBarrel_VerticalGrip_01",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_01/DA_UIMetaData_WeaponMod_UnderBarrel_VerticalGrip_01",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_FirearmMods.ST_ItemNames_FirearmMods",
        ItemNameKey: "ID_ITEMNAMES_FIREARMMODS_VERTICAL_GRIP_I",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_FirearmMods.ST_ItemDescriptions_FirearmMods",
        DescriptionKey: "ID_ITEMDESC_UNDERBARREL_VERTICALGRIP_01",
        QualityLevel: 1,
        IconPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_01/T_UI_Icon_WeaponMod_UnderBarrel_VerticalGrip_01.T_UI_Icon_WeaponMod_UnderBarrel_VerticalGrip_01",
        BigIconPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_01/T_UI_Icon_WeaponMod_UnderBarrel_VerticalGrip_01.T_UI_Icon_WeaponMod_UnderBarrel_VerticalGrip_01",
        EffectCount: 1,
        OuterDecodeError: UiMetaDataError);

    public static WeaponModPersistenceBatch2Entry PersistenceUnderBarrelVerticalGrip01 { get; } = new(
        PackageName: "DA_Persistence_WeaponMod_UnderBarrel_VerticalGrip_01",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_VerticalGrip_01/DA_Persistence_WeaponMod_UnderBarrel_VerticalGrip_01",
        IdentifierTag: "Online.Item.WeaponMod.UnderBarrel_VerticalGrip_01",
        AssetId: -1404148784);

    public static WeaponModVisualBatch2Entry VisualUnderBarrelHorizontalGrip01 { get; } = new(
        PackageName: "DA_Visual_WeaponMod_UnderBarrel_HorizontalGrip_01",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_FoldableGrip_01/DA_Visual_WeaponMod_UnderBarrel_HorizontalGrip_01");

    public static WeaponModUiMetaDataBatch2Entry UiMetaDataUnderBarrelHorizontalGrip01 { get; } = new(
        PackageName: "DA_UIMetaData_WeaponMod_UnderBarrel_HorizontalGrip_01",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_FoldableGrip_01/DA_UIMetaData_WeaponMod_UnderBarrel_HorizontalGrip_01",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_FirearmMods.ST_ItemNames_FirearmMods",
        ItemNameKey: "ID_ITEMNAMES_FIREARMMODS_HORIZONTAL_GRIP",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_FirearmMods.ST_ItemDescriptions_FirearmMods",
        DescriptionKey: "ID_ITEMDESC_UNDERBARREL_FOLDABLEGRIP_01",
        QualityLevel: 4,
        IconPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_FoldableGrip_01/T_UI_Icon_WeaponMod_UnderBarrel_HorizontalGrip_01.T_UI_Icon_WeaponMod_UnderBarrel_HorizontalGrip_01",
        BigIconPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_FoldableGrip_01/T_UI_Icon_WeaponMod_UnderBarrel_HorizontalGrip_01.T_UI_Icon_WeaponMod_UnderBarrel_HorizontalGrip_01",
        EffectCount: 3,
        OuterDecodeError: UiMetaDataError);

    public static WeaponModPersistenceBatch2Entry PersistenceUnderBarrelHorizontalGrip01 { get; } = new(
        PackageName: "DA_Persistence_WeaponMod_UnderBarrel_HorizontalGrip_01",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_FoldableGrip_01/DA_Persistence_WeaponMod_UnderBarrel_HorizontalGrip_01",
        IdentifierTag: "Online.Item.WeaponMod.UnderBarrel_FoldableGrip_01",
        AssetId: 1013182792);

    public static WeaponModVisualBatch2Entry VisualUnderBarrelAngledGrip03 { get; } = new(
        PackageName: "DA_Visual_WeaponMod_UnderBarrel_AngledGrip_03",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_03/DA_Visual_WeaponMod_UnderBarrel_AngledGrip_03");

    public static WeaponModUiMetaDataBatch2Entry UiMetaDataUnderBarrelAngledGrip03 { get; } = new(
        PackageName: "DA_UIMetaData_WeaponMod_UnderBarrel_AngledGrip_03",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_03/DA_UIMetaData_WeaponMod_UnderBarrel_AngledGrip_03",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_FirearmMods.ST_ItemNames_FirearmMods",
        ItemNameKey: "ID_ITEMNAMES_FIREARMMODS_ANGLED_GRIP_III",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_FirearmMods.ST_ItemDescriptions_FirearmMods",
        DescriptionKey: "ID_ITEMDESC_UNDERBARREL_ANGLEDGRIP_03",
        QualityLevel: 3,
        IconPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_03/T_UI_Icon_WeaponMod_UnderBarrel_AngledGrip_03.T_UI_Icon_WeaponMod_UnderBarrel_AngledGrip_03",
        BigIconPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_03/T_UI_Icon_WeaponMod_UnderBarrel_AngledGrip_03.T_UI_Icon_WeaponMod_UnderBarrel_AngledGrip_03",
        EffectCount: 2,
        OuterDecodeError: UiMetaDataError);

    public static WeaponModPersistenceBatch2Entry PersistenceUnderBarrelAngledGrip03 { get; } = new(
        PackageName: "DA_Persistence_WeaponMod_UnderBarrel_AngledGrip_03",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_03/DA_Persistence_WeaponMod_UnderBarrel_AngledGrip_03",
        IdentifierTag: "Online.Item.WeaponMod.UnderBarrel_AngledGrip_03",
        AssetId: -1131982378);

    public static WeaponModVisualBatch2Entry VisualUnderBarrelAngledGrip02 { get; } = new(
        PackageName: "DA_Visual_WeaponMod_UnderBarrel_AngledGrip_02",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_02/DA_Visual_WeaponMod_UnderBarrel_AngledGrip_02");

    public static WeaponModUiMetaDataBatch2Entry UiMetaDataUnderBarrelAngledGrip02 { get; } = new(
        PackageName: "DA_UIMetaData_WeaponMod_UnderBarrel_AngledGrip_02",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_02/DA_UIMetaData_WeaponMod_UnderBarrel_AngledGrip_02",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_FirearmMods.ST_ItemNames_FirearmMods",
        ItemNameKey: "ID_ITEMNAMES_FIREARMMODS_ANGLED_GRIP_II",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_FirearmMods.ST_ItemDescriptions_FirearmMods",
        DescriptionKey: "ID_ITEMDESC_UNDERBARREL_ANGLEDGRIP_02",
        QualityLevel: 2,
        IconPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_02/T_UI_Icon_WeaponMod_UnderBarrel_AngledGrip_02.T_UI_Icon_WeaponMod_UnderBarrel_AngledGrip_02",
        BigIconPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_02/T_UI_Icon_WeaponMod_UnderBarrel_AngledGrip_02.T_UI_Icon_WeaponMod_UnderBarrel_AngledGrip_02",
        EffectCount: 1,
        OuterDecodeError: UiMetaDataError);

    public static WeaponModPersistenceBatch2Entry PersistenceUnderBarrelAngledGrip02 { get; } = new(
        PackageName: "DA_Persistence_WeaponMod_UnderBarrel_AngledGrip_02",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_02/DA_Persistence_WeaponMod_UnderBarrel_AngledGrip_02",
        IdentifierTag: "Online.Item.WeaponMod.UnderBarrel_AngledGrip_02",
        AssetId: -1681246336);

    public static WeaponModVisualBatch2Entry VisualUnderBarrelAngledGrip01 { get; } = new(
        PackageName: "DA_Visual_WeaponMod_UnderBarrel_AngledGrip_01",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_01/DA_Visual_WeaponMod_UnderBarrel_AngledGrip_01");

    public static WeaponModUiMetaDataBatch2Entry UiMetaDataUnderBarrelAngledGrip01 { get; } = new(
        PackageName: "DA_UIMetaData_WeaponMod_UnderBarrel_AngledGrip_01",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_01/DA_UIMetaData_WeaponMod_UnderBarrel_AngledGrip_01",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_FirearmMods.ST_ItemNames_FirearmMods",
        ItemNameKey: "ID_ITEMNAMES_FIREARMMODS_ANGLED_GRIP_I",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_FirearmMods.ST_ItemDescriptions_FirearmMods",
        DescriptionKey: "ID_ITEMDESC_UNDERBARREL_ANGLEDGRIP_01",
        QualityLevel: 1,
        IconPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_01/T_UI_Icon_WeaponMod_UnderBarrel_AngledGrip_01.T_UI_Icon_WeaponMod_UnderBarrel_AngledGrip_01",
        BigIconPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_01/T_UI_Icon_WeaponMod_UnderBarrel_AngledGrip_01.T_UI_Icon_WeaponMod_UnderBarrel_AngledGrip_01",
        EffectCount: 1,
        OuterDecodeError: UiMetaDataError);

    public static WeaponModPersistenceBatch2Entry PersistenceUnderBarrelAngledGrip01 { get; } = new(
        PackageName: "DA_Persistence_WeaponMod_UnderBarrel_AngledGrip_01",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_01/DA_Persistence_WeaponMod_UnderBarrel_AngledGrip_01",
        IdentifierTag: "Online.Item.WeaponMod.UnderBarrel_AngledGrip_01",
        AssetId: 346923872);

    public static WeaponModVisualBatch2Entry VisualTechProjectileSplitter { get; } = new(
        PackageName: "DA_Visual_WeaponMod_Tech_ProjectileSplitter",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/Tech_ProjectileSplitter/DA_Visual_WeaponMod_Tech_ProjectileSplitter");

    public static WeaponModUiMetaDataBatch2Entry UiMetaDataTechProjectileSplitter { get; } = new(
        PackageName: "DA_UIMetaData_WeaponMod_Tech_ProjectileSplitter",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/Tech_ProjectileSplitter/DA_UIMetaData_WeaponMod_Tech_ProjectileSplitter",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_FirearmMods.ST_ItemNames_FirearmMods",
        ItemNameKey: "ID_ITEMNAMES_FIREARMMODS_ANVIL_SPLITTER_LEGACY_ALT1",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_FirearmMods.ST_ItemDescriptions_FirearmMods",
        DescriptionKey: "ID_ITEMDESC_TECH_PROJECTILESPLITTER_LEGACY",
        QualityLevel: 5,
        IconPath: "/Game/Pioneer/Items/WeaponMod/Tech_ProjectileSplitter/T_UI_Icon_WeaponMod_Tech_ProjectileSplitter.T_UI_Icon_WeaponMod_Tech_ProjectileSplitter",
        BigIconPath: "/Game/Pioneer/Items/WeaponMod/Tech_ProjectileSplitter/T_UI_Icon_WeaponMod_Tech_ProjectileSplitter.T_UI_Icon_WeaponMod_Tech_ProjectileSplitter",
        EffectCount: 0,
        OuterDecodeError: UiMetaDataError);

    public static WeaponModPersistenceBatch2Entry PersistenceTechProjectileSplitter { get; } = new(
        PackageName: "DA_Persistence_WeaponMod_Tech_ProjectileSplitter",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/Tech_ProjectileSplitter/DA_Persistence_WeaponMod_Tech_ProjectileSplitter",
        IdentifierTag: "Online.Item.WeaponMod.Tech_ProjectileSplitter",
        AssetId: -2130292638);

    public static WeaponModVisualBatch2Entry VisualStockStable03 { get; } = new(
        PackageName: "DA_Visual_WeaponMod_Stock_Stable_03",
        AssetPath: "/Game/Pioneer/Items/WeaponMod/Stock_Stable_03/DA_Visual_WeaponMod_Stock_Stable_03");

    public static IReadOnlyList<WeaponModPersistenceBatch2Entry> PersistenceEntries { get; } =
    [
        PersistenceUnderBarrelVerticalGrip03,
        PersistenceUnderBarrelVerticalGrip02,
        PersistenceUnderBarrelVerticalGrip01,
        PersistenceUnderBarrelHorizontalGrip01,
        PersistenceUnderBarrelAngledGrip03,
        PersistenceUnderBarrelAngledGrip02,
        PersistenceUnderBarrelAngledGrip01,
        PersistenceTechProjectileSplitter,
    ];

    public static IReadOnlyList<WeaponModUiMetaDataBatch2Entry> UiMetaDataEntries { get; } =
    [
        UiMetaDataUnderBarrelVerticalGrip03,
        UiMetaDataUnderBarrelVerticalGrip02,
        UiMetaDataUnderBarrelVerticalGrip01,
        UiMetaDataUnderBarrelHorizontalGrip01,
        UiMetaDataUnderBarrelAngledGrip03,
        UiMetaDataUnderBarrelAngledGrip02,
        UiMetaDataUnderBarrelAngledGrip01,
        UiMetaDataTechProjectileSplitter,
    ];

    public static IReadOnlyList<WeaponModVisualBatch2Entry> VisualEntries { get; } =
    [
        VisualUnderBarrelVerticalGrip03,
        VisualUnderBarrelVerticalGrip02,
        VisualUnderBarrelVerticalGrip01,
        VisualUnderBarrelHorizontalGrip01,
        VisualUnderBarrelAngledGrip03,
        VisualUnderBarrelAngledGrip02,
        VisualUnderBarrelAngledGrip01,
        VisualTechProjectileSplitter,
        VisualStockStable03,
    ];
}
