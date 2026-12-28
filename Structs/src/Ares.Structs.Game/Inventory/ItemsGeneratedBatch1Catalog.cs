namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted localization entry preserving empty source strings as <see langword="null"/>.
/// </summary>
public sealed record ItemsGeneratedBatch1LocalizationEntry(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

/// <summary>
/// Extracted <c>DA_Persistence_*</c> export from <c>/Game/Pioneer/Items/_Generated_/</c>.
/// </summary>
public sealed record ItemsGeneratedBatch1PersistenceEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? IdentifierTagName,
    int AssetId);

/// <summary>
/// Extracted <c>ItemEffectData</c> element from a <c>UIGameplayItemMetaDataItem</c> export.
/// </summary>
public sealed record ItemsGeneratedBatch1EffectEntry(
    bool UseStaticTitle,
    ItemsGeneratedBatch1LocalizationEntry? StaticTitle,
    ItemsGeneratedBatch1LocalizationEntry? TextFormat,
    double ModifierValue,
    bool AlwaysShowSign,
    int EffectType);

/// <summary>
/// Extracted <c>UIGameplayItemMetaDataItem</c> export from <c>/Game/Pioneer/Items/_GENERATED_/</c>.
/// </summary>
public sealed record ItemsGeneratedBatch1UiMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    ItemsGeneratedBatch1LocalizationEntry? ItemName,
    ItemsGeneratedBatch1LocalizationEntry? Description,
    int? QualityLevel,
    IReadOnlyList<string> DisplayTags,
    string? TinyIconPath,
    string? IconPath,
    string? BigIconPath,
    IReadOnlyList<ItemsGeneratedBatch1EffectEntry>? ItemEffectData);

/// <summary>
/// Extracted <c>UIIntegerStat</c> entry inside a <c>UIStatsGroup</c>.
/// </summary>
public sealed record ItemsGeneratedBatch1IntegerStatEntry(
    string ExportName,
    int StatValue,
    ItemsGeneratedBatch1LocalizationEntry? StatName);

/// <summary>
/// Extracted <c>UIStatsGroup</c> entry inside a <c>UIStatsMetaDataItem</c>.
/// </summary>
public sealed record ItemsGeneratedBatch1StatGroupEntry(
    string ExportName,
    IReadOnlyList<ItemsGeneratedBatch1IntegerStatEntry> Stats);

/// <summary>
/// Extracted <c>UIStatsMetaDataItem</c> export from <c>/Game/Pioneer/Items/_GENERATED_/</c>.
/// </summary>
public sealed record ItemsGeneratedBatch1StatsMetadataEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    IReadOnlyList<ItemsGeneratedBatch1StatGroupEntry>? StatGroups);

/// <summary>
/// Extracted attack metric entry from <c>DA_BasicMeleeWeapon_Metrics_New</c>.
/// </summary>
public sealed record ItemsGeneratedBatch1MeleeAttackMetrics(
    string? MeleeTag,
    string? AnimSequence,
    double BlendOutPoint,
    double Damage,
    double DamageRadius,
    double StaminaCost,
    double KnockbackForce,
    IReadOnlyList<double> MaxVerticalDeltaAngle,
    double CameraSteeringStrength,
    bool RootWarp,
    bool ShouldAlignToTarget,
    double MaxRotationDelta,
    double MagnetismStrength,
    double MinWarpRange,
    double MaxWarpRange,
    double TransitionToDamageTime,
    double DamageTime,
    double RecoveryTime,
    bool CanCombo,
    double MinDelayBeforeNewAttack,
    double MaxDelayBeforeNewAttack,
    double AnimationSpeedScale,
    int MeleeSwingTransformCount);

/// <summary>
/// Extracted <c>DA_BasicMeleeWeapon_Metrics_New</c> export.
/// </summary>
public sealed record ItemsGeneratedBatch1MeleeWeaponMetricsEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    double AngleThresholdForUpAttack,
    double HeightThresholdForUpAttack,
    IReadOnlyList<ItemsGeneratedBatch1MeleeAttackMetrics> AttackMetrics);

/// <summary>
/// Undecoded outer <c>UIMetaDataAsset</c> export preserved with <see langword="null"/> properties.
/// </summary>
public sealed record ItemsGeneratedBatch1UndecodedExportEntry(
    string AssetName,
    string PackagePath,
    string ExportName,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified catalog for extracted batch 1 from <c>/Game/Pioneer/Items/_GENERATED_/</c> (25 packages / 47 exports).
/// </summary>
public static class ItemsGeneratedBatch1Catalog
{
    public const int PackageCount = 25;
    public const int ExportCount = 47;
    public const int CompleteExportCount = 27;
    public const int UndecodedExportCount = 20;

    public static IReadOnlyList<ItemsGeneratedBatch1PersistenceEntry> PersistenceEntries { get; } =
    [
        new ItemsGeneratedBatch1PersistenceEntry("DA_Persistence_AIImpactBomb", "/Game/Pioneer/Items/_Generated_/AIWorldItem/ExplosionThrowable/AIImpactBomb/DA_Persistence_AIImpactBomb", "DA_Persistence_AIImpactBomb", "Online.Item.Gadget.Throwable.AIImpactBomb", -1963367196),
        new ItemsGeneratedBatch1PersistenceEntry("DA_Persistence_AIStunProximityGrenade", "/Game/Pioneer/Items/_Generated_/AIWorldItem/ExplosionThrowable/AIStunProximityGrenade/DA_Persistence_AIStunProximityGrenade", "DA_Persistence_AIStunProximityGrenade", "Online.Item.Gadget.Throwable.AIStunProximityGrenade", -562465854),
        new ItemsGeneratedBatch1PersistenceEntry("DA_Persistence_AITimedExplosionGrenade", "/Game/Pioneer/Items/_Generated_/AIWorldItem/ExplosionThrowable/AITimedExplosionGrenade/DA_Persistence_AITimedExplosionGrenade", "DA_Persistence_AITimedExplosionGrenade", "Online.Item.Gadget.Throwable.AITimedExplosionGrenade", -1702164942),
        new ItemsGeneratedBatch1PersistenceEntry("DA_Persistence_CommonBinoculars", "/Game/Pioneer/Items/_Generated_/Binoculars/CommonBinoculars/DA_Persistence_CommonBinoculars", "DA_Persistence_CommonBinoculars", "Online.Item.Gadget.Consumable.CommonBinoculars", 762762439),
    ];

    public static IReadOnlyList<ItemsGeneratedBatch1UiMetadataEntry> UiMetadataEntries { get; } =
    [
        new ItemsGeneratedBatch1UiMetadataEntry(
            "DA_UIMetaData_CommonBinoculars",
            "/Game/Pioneer/Items/_GENERATED_/Binoculars/CommonBinoculars/DA_UIMetaData_CommonBinoculars",
            "UIGameplayItemMetaDataItem_2",
            null,
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Gadgets.ST_ItemNames_Gadgets", "ID_ITEMNAMES_GADGETS_BINOCULARS", null),
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Gadgets.ST_ItemDescriptions_Gadgets", "ID_ITEMDESC_COMMONBINOCULARS", null),
            1,
            ["UI.ItemClassification.Category.Gadget"],
            null,
            "/Game/Pioneer/Items/_GENERATED_/Binoculars/CommonBinoculars/T_UI_Icon_CommonBinoculars.T_UI_Icon_CommonBinoculars",
            "/Game/Pioneer/Items/_GENERATED_/Binoculars/CommonBinoculars/T_UI_Icon_CommonBinoculars.T_UI_Icon_CommonBinoculars",
            null),
        new ItemsGeneratedBatch1UiMetadataEntry(
            "DA_UIMetaData_BasicStickyGrenade",
            "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/BasicStickyGrenade/DA_UIMetaData_BasicStickyGrenade",
            "UIGameplayItemMetaDataItem_0",
            null,
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Throwables.ST_ItemNames_Throwables", "ID_ITEMNAMES_THROWABLES_SNAP_BLAST_GRENADE", null),
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Throwables.ST_ItemDescriptions_Throwables", "ID_ITEMDESC_BASICSTICKYGRENADE", null),
            2,
            ["UI.ItemClassification.Category.Utility.Grenade"],
            null,
            "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/BasicStickyGrenade/T_UI_Icon_BasicStickyGrenade.T_UI_Icon_BasicStickyGrenade",
            "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/BasicStickyGrenade/T_UI_Icon_BasicStickyGrenade.T_UI_Icon_BasicStickyGrenade",
            [
                new ItemsGeneratedBatch1EffectEntry(true, new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_FLATDAMAGE", null), new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_DEFAULT", null), 70, false, 2),
                new ItemsGeneratedBatch1EffectEntry(true, new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_RADIUS", null), new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_RADIUS_METERS", null), 7.5, false, 2),
            ]),
        new ItemsGeneratedBatch1UiMetadataEntry(
            "DA_UIMetaData_HEGrenade",
            "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/DA_UIMetaData_HEGrenade",
            "UIGameplayItemMetaDataItem_13",
            null,
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Throwables.ST_ItemNames_Throwables", "ID_ITEMNAMES_THROWABLES_HEAVY_FUZE_GRENADE", null),
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Throwables.ST_ItemDescriptions_Throwables", "ID_ITEMDESC_HEGRENADE", null),
            3,
            ["UI.ItemClassification.Category.Utility.Grenade"],
            null,
            "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/T_UI_Icon_HEGrenade.T_UI_Icon_HEGrenade",
            "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/T_UI_Icon_HEGrenade.T_UI_Icon_HEGrenade",
            [
                new ItemsGeneratedBatch1EffectEntry(true, new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_FLATDAMAGE", null), new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_DEFAULT", null), 80, false, 2),
                new ItemsGeneratedBatch1EffectEntry(true, new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_RADIUS", null), new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_RADIUS_METERS", null), 7.5, false, 2),
            ]),
        new ItemsGeneratedBatch1UiMetadataEntry(
            "DA_UIMetaData_StickyRemoteGrenade",
            "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/StickyRemoteGrenade/DA_UIMetaData_StickyRemoteGrenade",
            "UIGameplayItemMetaDataItem_3",
            null,
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Throwables.ST_ItemNames_Throwables", "ID_ITEMNAMES_THROWABLES_TRIGGER_NADE", null),
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Throwables.ST_ItemDescriptions_Throwables", "ID_ITEMDESC_STICKYREMOTEGRENADE", null),
            3,
            ["UI.ItemClassification.Category.Utility.Mine"],
            null,
            "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/StickyRemoteGrenade/T_UI_Icon_StickyRemoteGrenade.T_UI_Icon_StickyRemoteGrenade",
            "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/StickyRemoteGrenade/T_UI_Icon_StickyRemoteGrenade.T_UI_Icon_StickyRemoteGrenade",
            [
                new ItemsGeneratedBatch1EffectEntry(true, new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_FLATDAMAGE", null), new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_DEFAULT", null), 90, false, 2),
                new ItemsGeneratedBatch1EffectEntry(true, new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_RADIUS", null), new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_RADIUS_METERS", null), 7.5, false, 2),
            ]),
        new ItemsGeneratedBatch1UiMetadataEntry(
            "DA_UIMetaData_StunGrenade",
            "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/StunGrenade/DA_UIMetaData_StunGrenade",
            "UIGameplayItemMetaDataItem_1",
            null,
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Throwables.ST_ItemNames_Throwables", "ID_ITEMNAMES_THROWABLES_SHOWSTOPPER", null),
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Throwables.ST_ItemDescriptions_Throwables", "ID_ITEMDESC_STUNGRENADE", null),
            3,
            ["UI.ItemClassification.Category.Utility.Grenade"],
            null,
            "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/StunGrenade/T_UI_Icon_StunGrenade.T_UI_Icon_StunGrenade",
            "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/StunGrenade/T_UI_Icon_StunGrenade.T_UI_Icon_StunGrenade",
            [
                new ItemsGeneratedBatch1EffectEntry(true, new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_STUNINTENSITY_ARC", null), new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_STUNINTENSITY_VALUE_HIGH", null), 0, false, 2),
                new ItemsGeneratedBatch1EffectEntry(true, new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_STUNDURATION_PLAYER", null), new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_DURATION_SECONDS", null), 2, false, 2),
                new ItemsGeneratedBatch1EffectEntry(true, new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_RADIUS", null), new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_RADIUS_METERS", null), 6, false, 2),
            ]),
        new ItemsGeneratedBatch1UiMetadataEntry(
            "DA_UIMetaData_KeyItem_RaiderHatchKey",
            "/Game/Pioneer/Items/_GENERATED_/Lootable/KeyItem_RaiderHatchKey/DA_UIMetaData_KeyItem_RaiderHatchKey",
            "UIGameplayItemMetaDataItem_0",
            null,
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_RAIDER_HATCH_KEY", null),
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_RAIDER_HATCH_KEY", null),
            3,
            ["UI.ItemClassification.Category.Utility.Key"],
            null,
            "/Game/Pioneer/Items/_GENERATED_/Lootable/KeyItem_RaiderHatchKey/T_UI_Icon_KeyItem_RaiderHatchKey.T_UI_Icon_KeyItem_RaiderHatchKey",
            "/Game/Pioneer/Items/_GENERATED_/Lootable/KeyItem_RaiderHatchKey/T_UI_Icon_KeyItem_RaiderHatchKey.T_UI_Icon_KeyItem_RaiderHatchKey",
            null),
        new ItemsGeneratedBatch1UiMetadataEntry(
            "DA_UIMetaData_BasicMeleeWeapon",
            "/Game/Pioneer/Items/_GENERATED_/P2Prototype/BasicMeleeWeapon/DA_UIMetaData_BasicMeleeWeapon",
            "UIGameplayItemMetaDataItem_4",
            null,
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_RAIDER_TOOL", null),
            null,
            1,
            ["UI.ItemClassification.Category.MeleeWeapon"],
            null,
            "/Game/Pioneer/Items/_GENERATED_/P2Prototype/BasicMeleeWeapon/T_UI_Icon_BasicMeleeWeapon_A.T_UI_Icon_BasicMeleeWeapon_A",
            "/Game/Pioneer/Items/_GENERATED_/P2Prototype/BasicMeleeWeapon/T_UI_Icon_BasicMeleeWeapon_A.T_UI_Icon_BasicMeleeWeapon_A",
            null),
        new ItemsGeneratedBatch1UiMetadataEntry(
            "DA_UIMetaData_GrindCurrency",
            "/Game/Pioneer/Items/_GENERATED_/P2Prototype/GrindCurrency/DA_UIMetaData_GrindCurrency",
            "UIGameplayItemMetaDataItem_2",
            null,
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Currency.ST_Currency", "ID_CURRENCY_COINS", null),
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Currency.ST_Currency", "ID_CURRENCY_COINS_DESCRIPTION", null),
            null,
            ["UI.ItemClassification.Category.Currency"],
            "/Game/Pioneer/Items/_GENERATED_/P2Prototype/GrindCurrency/T_UI_GrindCurrencyImproved.T_UI_GrindCurrencyImproved",
            "/Game/Pioneer/Items/_GENERATED_/P2Prototype/GrindCurrency/T_UI_Currency_Grind_3d.T_UI_Currency_Grind_3d",
            "/Game/Pioneer/Items/_GENERATED_/P2Prototype/GrindCurrency/T_UI_Currency_Grind_3d.T_UI_Currency_Grind_3d",
            null),
        new ItemsGeneratedBatch1UiMetadataEntry(
            "DA_UIMetaData_AdrenalinShot",
            "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/AdrenalinShot/DA_UIMetaData_AdrenalinShot",
            "UIGameplayItemMetaDataItem_3",
            null,
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Consumables.ST_ItemNames_Consumables", "ID_ITEMNAMES_CONSUMABLES_ADRENALINE_SHOT", null),
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Consumables.ST_ItemDescriptions_Consumables", "ID_ITEMDESC_ADRENALINSHOT", null),
            1,
            ["UI.ItemClassification.Category.Utility.Regenerative"],
            null,
            "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/AdrenalinShot/T_UI_Icon_AdrenalinShot.T_UI_Icon_AdrenalinShot",
            "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/AdrenalinShot/T_UI_Icon_AdrenalinShot.T_UI_Icon_AdrenalinShot",
            [
                new ItemsGeneratedBatch1EffectEntry(true, new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_STAMINAREGEN", null), new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_PERSECONDS", null), 5, false, 2),
                new ItemsGeneratedBatch1EffectEntry(true, new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_DURATION", null), new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_DURATION_SECONDS", null), 10, false, 2),
                new ItemsGeneratedBatch1EffectEntry(true, new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_INTERACTIONTIME", null), new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_DURATION_SECONDS", null), 1, false, 2),
            ]),
        new ItemsGeneratedBatch1UiMetadataEntry(
            "DA_UIMetaData_Armorpack",
            "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/ArmorPack/DA_UIMetaData_Armorpack",
            "UIGameplayItemMetaDataItem_1",
            null,
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Consumables.ST_ItemNames_Consumables", "ID_ITEMNAMES_CONSUMABLES_ARMOR_PATCHER", null),
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Consumables.ST_ItemDescriptions_Consumables", "ID_ITEMDESC_ARMORPACK", null),
            3,
            ["UI.ItemClassification.Category.Utility.Regenerative"],
            null,
            "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/ArmorPack/T_UI_Icon_Armorpack.T_UI_Icon_Armorpack",
            "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/ArmorPack/T_UI_Icon_Armorpack.T_UI_Icon_Armorpack",
            [
                new ItemsGeneratedBatch1EffectEntry(true, new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_FLATARMORREPAIR", null), new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_DEFAULT", null), 50, false, 2),
                new ItemsGeneratedBatch1EffectEntry(true, new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_INTERACTIONTIME", null), new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_DURATION_SECONDS", null), 5, false, 2),
            ]),
        new ItemsGeneratedBatch1UiMetadataEntry(
            "DA_UIMetaData_HealthPack_01",
            "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/HealthPack_01/DA_UIMetaData_HealthPack_01",
            "UIGameplayItemMetaDataItem_71",
            null,
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Consumables.ST_ItemNames_Consumables", "ID_ITEMNAMES_CONSUMABLES_VITA_SHOT", null),
            new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Consumables.ST_ItemDescriptions_Consumables", "ID_ITEMDESC_HEALTHPACK_01", null),
            3,
            ["UI.ItemClassification.Category.Utility.Regenerative"],
            null,
            "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/HealthPack_01/T_UI_Icon_HealthPack_01.T_UI_Icon_HealthPack_01",
            "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/HealthPack_01/T_UI_Icon_HealthPack_01.T_UI_Icon_HealthPack_01",
            [
                new ItemsGeneratedBatch1EffectEntry(true, new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_FLATHEALING", null), new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_DEFAULT", null), 50, false, 2),
                new ItemsGeneratedBatch1EffectEntry(true, new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_INTERACTIONTIME", null), new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_DURATION_SECONDS", null), 4, false, 2),
            ]),
    ];

    public static IReadOnlyList<ItemsGeneratedBatch1StatsMetadataEntry> StatsMetadataEntries { get; } =
    [
        new ItemsGeneratedBatch1StatsMetadataEntry("DA_UIMetaData_CommonBinoculars_Stats", "/Game/Pioneer/Items/_GENERATED_/Binoculars/CommonBinoculars/DA_UIMetaData_CommonBinoculars_Stats", "UIStatsMetaDataItem_2", null, null),
        new ItemsGeneratedBatch1StatsMetadataEntry("DA_UIMetaData_BasicStickyGrenade_Stats", "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/BasicStickyGrenade/DA_UIMetaData_BasicStickyGrenade_Stats", "UIStatsMetaDataItem_0", null, null),
        new ItemsGeneratedBatch1StatsMetadataEntry("DA_UIMetaData_StickyRemoteGrenade_Stats", "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/StickyRemoteGrenade/DA_UIMetaData_StickyRemoteGrenade_Stats", "UIStatsMetaDataItem_3", null, null),
        new ItemsGeneratedBatch1StatsMetadataEntry("DA_UIMetaData_StunGrenade_Stats", "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/StunGrenade/DA_UIMetaData_StunGrenade_Stats", "UIStatsMetaDataItem_1", null, null),
        new ItemsGeneratedBatch1StatsMetadataEntry("DA_UIMetaData_KeyItem_RaiderHatchKey_Stats", "/Game/Pioneer/Items/_GENERATED_/Lootable/KeyItem_RaiderHatchKey/DA_UIMetaData_KeyItem_RaiderHatchKey_Stats", "UIStatsMetaDataItem_0", null, null),
        new ItemsGeneratedBatch1StatsMetadataEntry("DA_UIMetaData_BasicMeleeWeapon_Stats", "/Game/Pioneer/Items/_GENERATED_/P2Prototype/BasicMeleeWeapon/DA_UIMetaData_BasicMeleeWeapon_Stats", "UIStatsMetaDataItem_4", null, null),
        new ItemsGeneratedBatch1StatsMetadataEntry("DA_UIMetaData_AdrenalinShot_Stats", "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/AdrenalinShot/DA_UIMetaData_AdrenalinShot_Stats", "UIStatsMetaDataItem_3", null, null),
        new ItemsGeneratedBatch1StatsMetadataEntry(
            "DA_UIMetaData_Armorpack_Stats",
            "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/ArmorPack/DA_UIMetaData_Armorpack_Stats",
            "UIStatsMetaDataItem_1",
            null,
            [
                new ItemsGeneratedBatch1StatGroupEntry(
                    "UIStatsGroup_0",
                    [
                        new ItemsGeneratedBatch1IntegerStatEntry("UIIntegerStat_0", 3, new ItemsGeneratedBatch1LocalizationEntry("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats.ST_Stats", "ID_STATS_CHARGES", null)),
                    ]),
            ]),
        new ItemsGeneratedBatch1StatsMetadataEntry("DA_UIMetaData_HealthPack_01_Stats", "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/HealthPack_01/DA_UIMetaData_HealthPack_01_Stats", "UIStatsMetaDataItem_1", null, null),
    ];

    public static ItemsGeneratedBatch1MeleeWeaponMetricsEntry MeleeWeaponMetrics { get; } = new(
        "DA_BasicMeleeWeapon_Metrics_New",
        "/Game/Pioneer/Items/_GENERATED_/P2Prototype/BasicMeleeWeapon/DA_BasicMeleeWeapon_Metrics_New",
        "DA_BasicMeleeWeapon_Metrics_New",
        25,
        20,
        [
            new ItemsGeneratedBatch1MeleeAttackMetrics(
                "Ability.MeleeWeapon.LightAttackFwd.1",
                null,
                1.5,
                25,
                75,
                20,
                6,
                [-45, 45],
                1,
                false,
                true,
                90,
                0,
                200,
                355,
                0.5,
                0.1,
                1,
                true,
                0.9,
                1.7,
                1,
                63),
            new ItemsGeneratedBatch1MeleeAttackMetrics(
                "Ability.MeleeWeapon.LightAttackFwd.2",
                null,
                2,
                25,
                75,
                20,
                6,
                [-45, 45],
                1,
                false,
                true,
                90,
                0,
                200,
                355,
                0.28,
                0.1,
                1,
                true,
                0.7,
                1.7,
                1,
                61),
            new ItemsGeneratedBatch1MeleeAttackMetrics(
                "Ability.MeleeWeapon.LightAttackVertical.1",
                null,
                2,
                25,
                75,
                20,
                6,
                [-45, 45],
                1,
                false,
                true,
                90,
                0,
                200,
                355,
                0.5,
                0.1,
                1,
                true,
                0.9,
                1.7,
                1,
                76),
            new ItemsGeneratedBatch1MeleeAttackMetrics(
                "Ability.MeleeWeapon.LightAttackVertical.2",
                null,
                2,
                25,
                75,
                20,
                6,
                [-45, 45],
                1,
                false,
                true,
                90,
                0,
                200,
                355,
                0.4,
                0.1,
                1,
                true,
                0.7,
                1.7,
                1,
                73),
            new ItemsGeneratedBatch1MeleeAttackMetrics(
                "Ability.MeleeWeapon.ExhaustedLightAttackFwd.1",
                null,
                1.5,
                25,
                75,
                20,
                6,
                [-45, 45],
                1,
                false,
                true,
                90,
                0,
                200,
                355,
                0.5,
                0.1,
                1,
                true,
                1.4,
                1.7,
                0.85,
                63),
            new ItemsGeneratedBatch1MeleeAttackMetrics(
                "Ability.MeleeWeapon.ExhaustedLightAttackFwd.2",
                null,
                2,
                25,
                75,
                20,
                6,
                [-45, 45],
                1,
                false,
                true,
                90,
                0,
                200,
                355,
                0.28,
                0.1,
                1,
                true,
                1.2,
                1.7,
                0.85,
                61),
            new ItemsGeneratedBatch1MeleeAttackMetrics(
                "Ability.MeleeWeapon.ExhaustedVerticalAttack.1",
                null,
                2,
                25,
                75,
                20,
                6,
                [-45, 45],
                1,
                false,
                true,
                90,
                0,
                200,
                355,
                0.5,
                0.1,
                1,
                true,
                1.4,
                1.7,
                0.85,
                76),
            new ItemsGeneratedBatch1MeleeAttackMetrics(
                "Ability.MeleeWeapon.ExhaustedVerticalAttack.2",
                null,
                2,
                25,
                75,
                20,
                6,
                [-45, 45],
                1,
                false,
                true,
                90,
                0,
                200,
                355,
                0.4,
                0.1,
                1,
                true,
                1.2,
                1.7,
                0.85,
                73),
        ]);

    public static IReadOnlyList<ItemsGeneratedBatch1UndecodedExportEntry> UndecodedExports { get; } =
    [
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_CommonBinoculars", "/Game/Pioneer/Items/_GENERATED_/Binoculars/CommonBinoculars/DA_UIMetaData_CommonBinoculars", "DA_UIMetaData_CommonBinoculars", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_CommonBinoculars_Stats", "/Game/Pioneer/Items/_GENERATED_/Binoculars/CommonBinoculars/DA_UIMetaData_CommonBinoculars_Stats", "DA_UIMetaData_CommonBinoculars_Stats", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_BasicStickyGrenade", "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/BasicStickyGrenade/DA_UIMetaData_BasicStickyGrenade", "DA_UIMetaData_BasicStickyGrenade", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_BasicStickyGrenade_Stats", "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/BasicStickyGrenade/DA_UIMetaData_BasicStickyGrenade_Stats", "DA_UIMetaData_BasicStickyGrenade_Stats", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_HEGrenade", "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/HEGrenade/DA_UIMetaData_HEGrenade", "DA_UIMetaData_HEGrenade", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_StickyRemoteGrenade", "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/StickyRemoteGrenade/DA_UIMetaData_StickyRemoteGrenade", "DA_UIMetaData_StickyRemoteGrenade", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_StickyRemoteGrenade_Stats", "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/StickyRemoteGrenade/DA_UIMetaData_StickyRemoteGrenade_Stats", "DA_UIMetaData_StickyRemoteGrenade_Stats", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_StunGrenade", "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/StunGrenade/DA_UIMetaData_StunGrenade", "DA_UIMetaData_StunGrenade", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_StunGrenade_Stats", "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/StunGrenade/DA_UIMetaData_StunGrenade_Stats", "DA_UIMetaData_StunGrenade_Stats", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_KeyItem_RaiderHatchKey", "/Game/Pioneer/Items/_GENERATED_/Lootable/KeyItem_RaiderHatchKey/DA_UIMetaData_KeyItem_RaiderHatchKey", "DA_UIMetaData_KeyItem_RaiderHatchKey", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_KeyItem_RaiderHatchKey_Stats", "/Game/Pioneer/Items/_GENERATED_/Lootable/KeyItem_RaiderHatchKey/DA_UIMetaData_KeyItem_RaiderHatchKey_Stats", "DA_UIMetaData_KeyItem_RaiderHatchKey_Stats", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_BasicMeleeWeapon", "/Game/Pioneer/Items/_GENERATED_/P2Prototype/BasicMeleeWeapon/DA_UIMetaData_BasicMeleeWeapon", "DA_UIMetaData_BasicMeleeWeapon", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_BasicMeleeWeapon_Stats", "/Game/Pioneer/Items/_GENERATED_/P2Prototype/BasicMeleeWeapon/DA_UIMetaData_BasicMeleeWeapon_Stats", "DA_UIMetaData_BasicMeleeWeapon_Stats", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_GrindCurrency", "/Game/Pioneer/Items/_GENERATED_/P2Prototype/GrindCurrency/DA_UIMetaData_GrindCurrency", "DA_UIMetaData_GrindCurrency", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_AdrenalinShot", "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/AdrenalinShot/DA_UIMetaData_AdrenalinShot", "DA_UIMetaData_AdrenalinShot", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_AdrenalinShot_Stats", "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/AdrenalinShot/DA_UIMetaData_AdrenalinShot_Stats", "DA_UIMetaData_AdrenalinShot_Stats", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_Armorpack", "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/ArmorPack/DA_UIMetaData_Armorpack", "DA_UIMetaData_Armorpack", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_Armorpack_Stats", "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/ArmorPack/DA_UIMetaData_Armorpack_Stats", "DA_UIMetaData_Armorpack_Stats", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_HealthPack_01", "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/HealthPack_01/DA_UIMetaData_HealthPack_01", "DA_UIMetaData_HealthPack_01", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
        new ItemsGeneratedBatch1UndecodedExportEntry("DA_UIMetaData_HealthPack_01_Stats", "/Game/Pioneer/Items/_GENERATED_/SimpleConsumable/HealthPack_01/DA_UIMetaData_HealthPack_01_Stats", "DA_UIMetaData_HealthPack_01_Stats", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
    ];
}
