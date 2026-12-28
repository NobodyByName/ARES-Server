using System.Collections.Immutable;

namespace Ares.Structs.Game.Items;

/// <summary>
/// Decoded string table reference for armor item metadata. Empty <c>Source</c> strings remain <c>null</c>.
/// </summary>
public sealed record ItemsArmorBatch1StringRef(
    string Namespace,
    string Key,
    string? Source);

/// <summary>
/// Decoded <c>ItemEffectData</c> modifier entry on an armor UI metadata export.
/// Absent <c>StaticTitle</c> entries (<c>History == None</c>) remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsArmorBatch1EffectEntry(
    bool UseStaticTitle,
    ItemsArmorBatch1StringRef? StaticTitle,
    ItemsArmorBatch1StringRef TextFormat,
    float ModifierValue,
    bool AlwaysShowSign,
    int EffectType);

/// <summary>
/// Decoded persistence asset (<c>DA_Persistence_Armor_*</c>) extracted from <c>/Game/Pioneer/Items/Armor/</c>.
/// </summary>
public sealed record ItemsArmorBatch1PersistenceEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Decoded redirector asset (<c>DA_Redirector_Armor_*_T0</c>) extracted from <c>/Game/Pioneer/Items/Armor/</c>.
/// Unresolved import refs (<c>PersistenceDataAsset</c>, <c>ActualItem</c>) remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsArmorBatch1RedirectorEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string? PersistenceDataAssetRef,
    string? ActualItemRef);

/// <summary>
/// Decoded armor UI metadata export (<c>UIGameplayItemMetaDataItem_*</c>) extracted from <c>/Game/Pioneer/Items/Armor/</c>.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> payloads, empty <c>Source</c> strings, absent <c>QualityLevel</c>,
/// and unresolved <c>PersistenceDataAsset</c> import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsArmorBatch1UiMetaDataEntry(
    string Name,
    string DataAssetPackage,
    string? OuterMetaDataAssetProperties,
    string ExportName,
    int SerialSize,
    string? PersistenceDataAssetRef,
    ItemsArmorBatch1StringRef ItemName,
    ItemsArmorBatch1StringRef Description,
    int? QualityLevel,
    ImmutableArray<string> DisplayTags,
    string TinyIconPath,
    string IconPath,
    string BigIconPath,
    ImmutableArray<ItemsArmorBatch1EffectEntry> ItemEffects);

/// <summary>
/// Verified catalog of all 12 remaining <c>DA_*</c> packages extracted from <c>/Game/Pioneer/Items/Armor/</c> (batch 1).
/// Covers all 18 exports (15 <c>complete</c>, 3 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors left <c>null</c>).
/// Zero guessed constants. Remaining unextracted count in <c>/Game/Pioneer/Items/Armor/</c>: <c>0</c>.
/// </summary>
public static class ItemsArmorBatch1Catalog
{
    public const int PackageCount = 12;
    public const int ExportCount = 18;
    public const int CompleteExportCount = 15;
    public const int ErrorExportCount = 3;
    public const int RemainingUnextractedCount = 0;

    private static readonly ItemsArmorBatch1StringRef s_armorNameNs_Heavy =
        new("/Game/Pioneer/UI/Localization/ST_ItemNames_Armors.ST_ItemNames_Armors", "ID_ITEMNAMES_ARMORS_HEAVY_SHIELD", null);
    private static readonly ItemsArmorBatch1StringRef s_armorDescNs_Heavy =
        new("/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Armors.ST_ItemDescriptions_Armors", "ID_ITEMDESC_ARMOR_HEAVYBODY", null);
    private static readonly ItemsArmorBatch1StringRef s_armorNameNs_Light =
        new("/Game/Pioneer/UI/Localization/ST_ItemNames_Armors.ST_ItemNames_Armors", "ID_ITEMNAMES_ARMORS_LIGHT_SHIELD", null);
    private static readonly ItemsArmorBatch1StringRef s_armorDescNs_Light =
        new("/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Armors.ST_ItemDescriptions_Armors", "ID_ITEMDESC_ARMOR_LIGHTBODY", null);
    private static readonly ItemsArmorBatch1StringRef s_armorNameNs_Medium =
        new("/Game/Pioneer/UI/Localization/ST_ItemNames_Armors.ST_ItemNames_Armors", "ID_ITEMNAMES_ARMORS_MEDIUM_SHIELD", null);
    private static readonly ItemsArmorBatch1StringRef s_armorDescNs_Medium =
        new("/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Armors.ST_ItemDescriptions_Armors", "ID_ITEMDESC_ARMOR_MEDIUMBODY", null);

    private static readonly ItemsArmorBatch1StringRef s_plateMitigationTitle =
        new("/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_ARMOR_PLATEMITIGATION", null);
    private static readonly ItemsArmorBatch1StringRef s_percentageFormat =
        new("/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_PERCENTAGE", null);
    private static readonly ItemsArmorBatch1StringRef s_moveSpeedNegFormat =
        new("/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers", "ID_ITEMSTATS_MODIFIERS_MOVEMENTSPEED_NEGATIVE", null);

    public static ImmutableArray<ItemsArmorBatch1PersistenceEntry> PersistenceAssets { get; } =
        ImmutableArray.Create<ItemsArmorBatch1PersistenceEntry>(
            new("DA_Persistence_Armor_DataPayload", "/Game/Pioneer/Items/Armor/DataPayload/DA_Persistence_Armor_DataPayload", 24, "Online.Item.Armor.DataPayload", -401373212),
            new("DA_Persistence_Armor_HeavyBody_T0", "/Game/Pioneer/Items/Armor/HeavyBody/Qualities/DA_Persistence_Armor_HeavyBody_T0", 24, "Online.Item.Armor.HeavyBody.T0", 203993527),
            new("DA_Persistence_Armor_LightBody", "/Game/Pioneer/Items/Armor/LightBody/DA_Persistence_Armor_LightBody", 24, "Online.Item.Armor.LightBody", 9197506),
            new("DA_Persistence_Armor_LightBody_T0", "/Game/Pioneer/Items/Armor/LightBody/Qualities/DA_Persistence_Armor_LightBody_T0", 24, "Online.Item.Armor.LightBody.T0", 1505999062),
            new("DA_Persistence_Armor_MediumBody", "/Game/Pioneer/Items/Armor/MediumBody/DA_Persistence_Armor_MediumBody", 24, "Online.Item.Armor.MediumBody", -2097404337),
            new("DA_Persistence_Armor_MediumBody_T0", "/Game/Pioneer/Items/Armor/MediumBody/Qualities/DA_Persistence_Armor_MediumBody_T0", 24, "Online.Item.Armor.MediumBody.T0", 1237209984));

    public static ImmutableArray<ItemsArmorBatch1RedirectorEntry> Redirectors { get; } =
        ImmutableArray.Create(
            new ItemsArmorBatch1RedirectorEntry("DA_Redirector_Armor_HeavyBody_T0", "/Game/Pioneer/Items/Armor/HeavyBody/Qualities/DA_Redirector_Armor_HeavyBody_T0", 14, null, null),
            new ItemsArmorBatch1RedirectorEntry("DA_Redirector_Armor_LightBody_T0", "/Game/Pioneer/Items/Armor/LightBody/Qualities/DA_Redirector_Armor_LightBody_T0", 14, null, null),
            new ItemsArmorBatch1RedirectorEntry("DA_Redirector_Armor_MediumBody_T0", "/Game/Pioneer/Items/Armor/MediumBody/Qualities/DA_Redirector_Armor_MediumBody_T0", 14, null, null));

    public static ImmutableArray<ItemsArmorBatch1UiMetaDataEntry> UiMetaDataExports { get; } =
        ImmutableArray.Create<ItemsArmorBatch1UiMetaDataEntry>(
            new(
                "DA_UIMetaData_Armor_HeavyBody",
                "/Game/Pioneer/Items/Armor/HeavyBody/DA_UIMetaData_Armor_HeavyBody",
                null,
                "UIGameplayItemMetaDataItem_1",
                181,
                null,
                s_armorNameNs_Heavy,
                s_armorDescNs_Heavy,
                null,
                ImmutableArray.Create("UI.ItemClassification.Category.Armor"),
                "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_ItemCategory_Armor_Heavy.T_UI_ItemCategory_Armor_Heavy",
                "/Game/Pioneer/Items/Armor/HeavyBody/T_UI_Icon_Armor_HeavyBody.T_UI_Icon_Armor_HeavyBody",
                "/Game/Pioneer/Items/Armor/HeavyBody/T_UI_Icon_Armor_HeavyBody.T_UI_Icon_Armor_HeavyBody",
                ImmutableArray<ItemsArmorBatch1EffectEntry>.Empty),
            new(
                "DA_UIMetaData_Armor_HeavyBody",
                "/Game/Pioneer/Items/Armor/HeavyBody/DA_UIMetaData_Armor_HeavyBody",
                null,
                "UIGameplayItemMetaDataItem_2",
                388,
                null,
                s_armorNameNs_Heavy,
                s_armorDescNs_Heavy,
                4,
                ImmutableArray.Create("UI.ItemClassification.Category.Armor"),
                "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_ItemCategory_Armor_Heavy.T_UI_ItemCategory_Armor_Heavy",
                "/Game/Pioneer/Items/Armor/HeavyBody/T_UI_Icon_Armor_HeavyBody.T_UI_Icon_Armor_HeavyBody",
                "/Game/Pioneer/Items/Armor/HeavyBody/T_UI_Icon_Armor_HeavyBody.T_UI_Icon_Armor_HeavyBody",
                ImmutableArray.Create(
                    new ItemsArmorBatch1EffectEntry(true, s_plateMitigationTitle, s_percentageFormat, 52.5f, false, 2),
                    new ItemsArmorBatch1EffectEntry(false, null, s_moveSpeedNegFormat, 10f, false, 1))),
            new(
                "DA_UIMetaData_Armor_LightBody",
                "/Game/Pioneer/Items/Armor/LightBody/DA_UIMetaData_Armor_LightBody",
                null,
                "UIGameplayItemMetaDataItem_1",
                181,
                null,
                s_armorNameNs_Light,
                s_armorDescNs_Light,
                null,
                ImmutableArray.Create("UI.ItemClassification.Category.Armor"),
                "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_ItemCategory_Armor_Light.T_UI_ItemCategory_Armor_Light",
                "/Game/Pioneer/Items/Armor/LightBody/T_UI_Icon_Armor_LightBody.T_UI_Icon_Armor_LightBody",
                "/Game/Pioneer/Items/Armor/LightBody/T_UI_Icon_Armor_LightBody.T_UI_Icon_Armor_LightBody",
                ImmutableArray<ItemsArmorBatch1EffectEntry>.Empty),
            new(
                "DA_UIMetaData_Armor_LightBody",
                "/Game/Pioneer/Items/Armor/LightBody/DA_UIMetaData_Armor_LightBody",
                null,
                "UIGameplayItemMetaDataItem_2",
                304,
                null,
                s_armorNameNs_Light,
                s_armorDescNs_Light,
                2,
                ImmutableArray.Create("UI.ItemClassification.Category.Armor"),
                "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_ItemCategory_Armor_Light.T_UI_ItemCategory_Armor_Light",
                "/Game/Pioneer/Items/Armor/LightBody/T_UI_Icon_Armor_LightBody.T_UI_Icon_Armor_LightBody",
                "/Game/Pioneer/Items/Armor/LightBody/T_UI_Icon_Armor_LightBody.T_UI_Icon_Armor_LightBody",
                ImmutableArray.Create(
                    new ItemsArmorBatch1EffectEntry(true, s_plateMitigationTitle, s_percentageFormat, 40f, false, 2))),
            new(
                "DA_UIMetaData_Armor_MediumBody",
                "/Game/Pioneer/Items/Armor/MediumBody/DA_UIMetaData_Armor_MediumBody",
                null,
                "UIGameplayItemMetaDataItem_1",
                183,
                null,
                s_armorNameNs_Medium,
                s_armorDescNs_Medium,
                null,
                ImmutableArray.Create("UI.ItemClassification.Category.Armor"),
                "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_ItemCategory_Armor_Medium.T_UI_ItemCategory_Armor_Medium",
                "/Game/Pioneer/Items/Armor/MediumBody/T_UI_Icon_Armor_MediumBody.T_UI_Icon_Armor_MediumBody",
                "/Game/Pioneer/Items/Armor/MediumBody/T_UI_Icon_Armor_MediumBody.T_UI_Icon_Armor_MediumBody",
                ImmutableArray<ItemsArmorBatch1EffectEntry>.Empty),
            new(
                "DA_UIMetaData_Armor_MediumBody",
                "/Game/Pioneer/Items/Armor/MediumBody/DA_UIMetaData_Armor_MediumBody",
                null,
                "UIGameplayItemMetaDataItem_2",
                390,
                null,
                s_armorNameNs_Medium,
                s_armorDescNs_Medium,
                3,
                ImmutableArray.Create("UI.ItemClassification.Category.Armor"),
                "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_ItemCategory_Armor_Medium.T_UI_ItemCategory_Armor_Medium",
                "/Game/Pioneer/Items/Armor/MediumBody/T_UI_Icon_Armor_MediumBody.T_UI_Icon_Armor_MediumBody",
                "/Game/Pioneer/Items/Armor/MediumBody/T_UI_Icon_Armor_MediumBody.T_UI_Icon_Armor_MediumBody",
                ImmutableArray.Create(
                    new ItemsArmorBatch1EffectEntry(true, s_plateMitigationTitle, s_percentageFormat, 42.5f, false, 2),
                    new ItemsArmorBatch1EffectEntry(false, null, s_moveSpeedNegFormat, 5f, false, 1))));
}
