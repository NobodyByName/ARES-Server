namespace Ares.Structs.Game.Items;

public sealed record GeneratedItemPersistenceBatch2Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public sealed record GeneratedItemUiMetaDataBatch2Entry(
    string PackageName,
    string AssetPath,
    string InnerExportName,
    string? PersistenceDataAssetPath,
    string? ItemNameNamespace,
    string? ItemNameKey,
    string? DescriptionNamespace,
    string? DescriptionKey,
    int? QualityLevel,
    IReadOnlyList<string>? DisplayTags,
    string? IconPath,
    string? BigIconPath,
    string OuterDecodeError);

public static class ItemsGeneratedBatch2Catalog
{
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    public static GeneratedItemPersistenceBatch2Entry PersistenceImpactExplosionSmall { get; } = new(
        PackageName: "DA_Persistence_ImpactExplosionSmall",
        AssetPath: "/Game/Pioneer/Items/_Generated_/ExplosionPayload/ImpactExplosionSmall/DA_Persistence_ImpactExplosionSmall",
        IdentifierTag: "Online.Item.Payload.Launcher.ImpactGrenade_Small",
        AssetId: 1354735086);

    public static GeneratedItemPersistenceBatch2Entry PersistenceHEGrenade { get; } = new(
        PackageName: "DA_Persistence_HEGrenade",
        AssetPath: "/Game/Pioneer/Items/_Generated_/ExplosionThrowable/HEGrenade/DA_Persistence_HEGrenade",
        IdentifierTag: "Online.Item.Gadget.Throwable.HEGrenade",
        AssetId: 787027311);

    public static GeneratedItemPersistenceBatch2Entry PersistenceHealthGrenade { get; } = new(
        PackageName: "DA_Persistence_HealthGrenade",
        AssetPath: "/Game/Pioneer/Items/_Generated_/ExplosionThrowable/HealthGrenade/DA_Persistence_HealthGrenade",
        IdentifierTag: "Online.Item.Gadget.Throwable.HealthGrenade",
        AssetId: -1328366809);

    public static GeneratedItemPersistenceBatch2Entry PersistenceStunGrenade { get; } = new(
        PackageName: "DA_Persistence_StunGrenade",
        AssetPath: "/Game/Pioneer/Items/_Generated_/ExplosionThrowable/StunGrenade/DA_Persistence_StunGrenade",
        IdentifierTag: "Online.Item.Gadget.Throwable.StunGrenade",
        AssetId: -2035840261);

    public static GeneratedItemPersistenceBatch2Entry PersistenceKineticLeapGadget { get; } = new(
        PackageName: "DA_Persistence_KineticLeapGadget",
        AssetPath: "/Game/Pioneer/Items/_Generated_/Gadget/KineticLeapGadget/DA_Persistence_KineticLeapGadget",
        IdentifierTag: "Online.Item.Gadget.Motion.KineticLeapGadget",
        AssetId: -1307209689);

    public static GeneratedItemUiMetaDataBatch2Entry UiMetaDataKineticLeapGadget { get; } = new(
        PackageName: "DA_UIMetaData_KineticLeapGadget",
        AssetPath: "/Game/Pioneer/Items/_Generated_/Gadget/KineticLeapGadget/DA_UIMetaData_KineticLeapGadget",
        InnerExportName: "UIGameplayItemMetaDataItem_4",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_Common.ST_Common",
        ItemNameKey: "ID_COMMON_DEPRECATED_DATA",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Common.ST_Common",
        DescriptionKey: "ID_COMMON_DEPRECATED_DATA",
        QualityLevel: 1,
        DisplayTags: ["UI.ItemClassification.Category.Gadget"],
        IconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Items/T_UI_Icon-KineticLeap.T_UI_Icon-KineticLeap",
        BigIconPath: "/Game/Pioneer/Core/UI/UI_Elements/Icons/Items/T_UI_Icon-KineticLeap.T_UI_Icon-KineticLeap",
        OuterDecodeError: UiMetaDataError);

    public static GeneratedItemUiMetaDataBatch2Entry UiMetaDataKineticLeapGadgetStats { get; } = new(
        PackageName: "DA_UIMetaData_KineticLeapGadget_Stats",
        AssetPath: "/Game/Pioneer/Items/_Generated_/Gadget/KineticLeapGadget/DA_UIMetaData_KineticLeapGadget_Stats",
        InnerExportName: "UIStatsMetaDataItem_4",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: null,
        ItemNameKey: null,
        DescriptionNamespace: null,
        DescriptionKey: null,
        QualityLevel: null,
        DisplayTags: null,
        IconPath: null,
        BigIconPath: null,
        OuterDecodeError: UiMetaDataError);

    public static GeneratedItemPersistenceBatch2Entry PersistenceKeyItemRaiderHatchKey { get; } = new(
        PackageName: "DA_Persistence_KeyItem_RaiderHatchKey",
        AssetPath: "/Game/Pioneer/Items/_Generated_/Lootable/KeyItem_RaiderHatchKey/DA_Persistence_KeyItem_RaiderHatchKey",
        IdentifierTag: "Online.Item.Misc.KeyItem_RaiderHatchKey",
        AssetId: -902952774);

    public static GeneratedItemPersistenceBatch2Entry PersistenceKeyItemSpaceportUtilityKey { get; } = new(
        PackageName: "DA_Persistence_KeyItem_SpaceportUtilityKey",
        AssetPath: "/Game/Pioneer/Items/_Generated_/Lootable/KeyItem_SpaceportUtilityKey/DA_Persistence_KeyItem_SpaceportUtilityKey",
        IdentifierTag: "Online.Item.Misc.KeyItem_SpaceportUtilityKey",
        AssetId: -195827994);

    public static GeneratedItemPersistenceBatch2Entry PersistenceKeyItemWaterTreatmentUtilityKey { get; } = new(
        PackageName: "DA_Persistence_KeyItem_WaterTreatmentUtilityKey",
        AssetPath: "/Game/Pioneer/Items/_Generated_/Lootable/KeyItem_WaterTreatmentUtilityKey/DA_Persistence_KeyItem_WaterTreatmentUtilityKey",
        IdentifierTag: "Online.Item.Misc.KeyItem_WaterTreatmentUtilityKey",
        AssetId: -774704080);

    public static GeneratedItemPersistenceBatch2Entry PersistenceSalvageGoldenBurgerman { get; } = new(
        PackageName: "DA_Persistence_Salvage_GoldenBurgerman",
        AssetPath: "/Game/Pioneer/Items/_Generated_/Lootable/Salvage_GoldenBurgerman/DA_Persistence_Salvage_GoldenBurgerman",
        IdentifierTag: "Online.Item.Misc.Salvage_GoldenBurgerman",
        AssetId: 634481484);

    public static GeneratedItemPersistenceBatch2Entry PersistenceBasicMeleeWeapon { get; } = new(
        PackageName: "DA_Persistence_BasicMeleeWeapon",
        AssetPath: "/Game/Pioneer/Items/_Generated_/P2Prototype/BasicMeleeWeapon/DA_Persistence_BasicMeleeWeapon",
        IdentifierTag: "Online.Item.MeleeWeapon.BasicMeleeWeapon",
        AssetId: 411757406);

    public static GeneratedItemPersistenceBatch2Entry PersistenceGrindCurrency { get; } = new(
        PackageName: "DA_Persistence_GrindCurrency",
        AssetPath: "/Game/Pioneer/Items/_Generated_/P2Prototype/GrindCurrency/DA_Persistence_GrindCurrency",
        IdentifierTag: "Online.Item.CraftingPart.GrindCurrency",
        AssetId: -898439395);

    public static GeneratedItemPersistenceBatch2Entry PersistenceAdrenalinShot { get; } = new(
        PackageName: "DA_Persistence_AdrenalinShot",
        AssetPath: "/Game/Pioneer/Items/_Generated_/SimpleConsumable/AdrenalinShot/DA_Persistence_AdrenalinShot",
        IdentifierTag: "Online.Item.Gadget.Consumable.AdrenalinShot",
        AssetId: 923438116);

    public static GeneratedItemPersistenceBatch2Entry PersistenceArmorpack { get; } = new(
        PackageName: "DA_Persistence_Armorpack",
        AssetPath: "/Game/Pioneer/Items/_Generated_/SimpleConsumable/ArmorPack/DA_Persistence_Armorpack",
        IdentifierTag: "Online.Item.Gadget.Consumable.Armorpack",
        AssetId: -380745354);

    public static GeneratedItemPersistenceBatch2Entry PersistenceHealthPack01 { get; } = new(
        PackageName: "DA_Persistence_HealthPack_01",
        AssetPath: "/Game/Pioneer/Items/_Generated_/SimpleConsumable/HealthPack_01/DA_Persistence_HealthPack_01",
        IdentifierTag: "Online.Item.Gadget.Consumable.HealthPack_01",
        AssetId: 2041238290);

    public static IReadOnlyList<GeneratedItemPersistenceBatch2Entry> PersistenceEntries { get; } =
    [
        PersistenceImpactExplosionSmall,
        PersistenceHEGrenade,
        PersistenceHealthGrenade,
        PersistenceStunGrenade,
        PersistenceKineticLeapGadget,
        PersistenceKeyItemRaiderHatchKey,
        PersistenceKeyItemSpaceportUtilityKey,
        PersistenceKeyItemWaterTreatmentUtilityKey,
        PersistenceSalvageGoldenBurgerman,
        PersistenceBasicMeleeWeapon,
        PersistenceGrindCurrency,
        PersistenceAdrenalinShot,
        PersistenceArmorpack,
        PersistenceHealthPack01,
    ];

    public static IReadOnlyList<GeneratedItemUiMetaDataBatch2Entry> UiMetaDataEntries { get; } =
    [
        UiMetaDataKineticLeapGadget,
        UiMetaDataKineticLeapGadgetStats,
    ];
}
