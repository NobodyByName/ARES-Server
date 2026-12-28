using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a firearm asset extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 11.
/// </summary>
public sealed record FirearmBatchElevenPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked quality redirector definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Qualities/</c> in batch 11.
/// Unresolved import references and absent fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchElevenRedirectorDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    string? ActualItem,
    int? QualityLevel);

/// <summary>
/// Verified cooked item effect modifier entry in batch 11. Empty <c>Source</c> strings
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchElevenItemEffectDefinition(
    string TextFormatNamespace,
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue,
    int EffectType);

/// <summary>
/// Verified cooked <c>UIGameplayItemMetaDataItem_*</c> inner export summary extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 11. Undecoded outer <c>UIMetaDataAsset</c>
/// exports, unresolved <c>PersistenceDataAsset</c> references, and absent/empty fields remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchElevenUiMetaDataItemDefinition(
    string PackagePath,
    string InnerExportName,
    string? OuterPayload,
    string? PersistenceDataAsset,
    string ItemNameNamespace,
    string ItemNameKey,
    string? ItemNameSource,
    string DescriptionNamespace,
    string DescriptionKey,
    string? DescriptionSource,
    int? QualityLevel,
    int? UpgradeLevel,
    ImmutableArray<string> DisplayTags,
    string TinyIconPath,
    string IconPath,
    string BigIconPath,
    ImmutableArray<FirearmBatchElevenItemEffectDefinition> ItemEffectData);

/// <summary>
/// Verified cooked floating-point stat export from
/// <c>DA_UIMetaData_HandCannon_SingleAction_01_Stats</c> in batch 11.
/// </summary>
public sealed record FirearmBatchElevenFloatingPointStatDefinition(
    string PackagePath,
    string ExportName,
    double StatValue,
    string DefaultFormatKey,
    int? CompareMode,
    string StatNameKey,
    int PropertyHash);

/// <summary>
/// Verified cooked progress-bar stat export from
/// <c>DA_UIMetaData_HandCannon_SingleAction_01_Stats</c> in batch 11.
/// </summary>
public sealed record FirearmBatchElevenProgressBarStatDefinition(
    string PackagePath,
    string ExportName,
    double StatValue,
    double StatMaximum,
    string StatNameKey,
    int PropertyHash);

/// <summary>
/// Verified cooked stat group entry count from
/// <c>DA_UIMetaData_HandCannon_SingleAction_01_Stats</c> in batch 11.
/// </summary>
public sealed record FirearmBatchElevenStatGroupDefinition(
    string PackagePath,
    string ExportName,
    int StatReferenceCount);

/// <summary>
/// Verified cooked <c>UIStatsMetaDataItem_4</c> entry from
/// <c>DA_UIMetaData_HandCannon_SingleAction_01_Stats</c> in batch 11. Unresolved
/// references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchElevenStatsMetaDataItemDefinition(
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int StatGroupCount);

/// <summary>
/// Verified cooked stat modifier entry inside <c>DA_StatModifiers_*</c> in batch 11.
/// </summary>
public sealed record FirearmBatchElevenStatModifierEntryDefinition(
    int Stat,
    int Operation,
    double Value);

/// <summary>
/// Verified cooked <c>DA_StatModifiers_*</c> asset extracted from batch 11.
/// </summary>
public sealed record FirearmBatchElevenStatModifiersDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<FirearmBatchElevenStatModifierEntryDefinition> Modifiers);

/// <summary>
/// Verified cooked <c>DA_Upgrade_*</c> asset extracted from
/// <c>/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Upgrades/</c> in batch 11.
/// Unresolved import refs, absent fields, and empty <c>Source</c> strings remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchElevenUpgradeDefinition(
    string PackagePath,
    string AssetName,
    string? WeaponMod,
    string DisplayNameNamespace,
    string DisplayNameKey,
    string? DisplayNameSource,
    string DescriptionNamespace,
    string DescriptionKey,
    string? DescriptionSource,
    string IconPath,
    bool? IsAscensionNode,
    ImmutableArray<string> ChildPaths,
    ImmutableArray<FirearmBatchElevenItemEffectDefinition> ItemEffectData);

/// <summary>
/// Verified cooked <c>DA_Visual_Upgrade_*</c> asset extracted from batch 11.
/// </summary>
public sealed record FirearmBatchElevenVisualUpgradeDefinition(
    string PackagePath,
    string AssetName,
    bool Audio,
    ImmutableArray<string> SoundParametersToWrite);

/// <summary>
/// Verified cooked dispersion state settings extracted from
/// <c>DA_DispersionState_HandCannon_SingleAction_01</c> in batch 11. Absent fields remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchElevenDispersionStateDefinition(
    string PackagePath,
    string AssetName,
    int SampleCount,
    double FireDispersionMax,
    double MaxDispersion,
    double MinDispersion,
    double RecoverySpeed,
    double ZoomDispersionScale,
    double ZoomDuration,
    double ZoomRecoveryMultiplier,
    double? VelocityDispersionMax,
    double? VelocityDispersion,
    double VelocityDispersionRecovery,
    double DispersionPopMax,
    double PopRecoverySpeed);

/// <summary>
/// Verified cooked item skin slot definition extracted from batch 11. Unresolved import
/// references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchElevenSkinSlotDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked recoil profile settings extracted from
/// <c>DA_RecoilProfile_HandCannon_SingleAction_01</c> in batch 11. Absent fields remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchElevenRecoilProfileDefinition(
    string PackagePath,
    string AssetName,
    int SampleCount,
    double RecoverySpeed,
    double AdsGainMultiplier,
    double LerpSpeed,
    double? RecoveryDelay,
    ImmutableArray<double>? YawProceduralRange,
    ImmutableArray<double> PitchProceduralRange);

/// <summary>
/// Verified cooked weapon animation fire action metadata extracted from
/// <c>DA_WeaponAnimations_HandCannon_SingleAction_01</c> in batch 11.
/// </summary>
public sealed record FirearmBatchElevenWeaponAnimationDefinition(
    string PackagePath,
    string AssetName,
    double FireEndBlendOutPoint,
    bool UseCustomAdsFireEnd,
    double AdsFireEndBlendOutPoint,
    bool UseCustomOneHandedFireAction,
    int FireActionCount,
    int AdsFireActionCount,
    int OneHandedFireActionCount,
    int AdsOneHandedFireActionCount);

/// <summary>
/// Records an undecoded or errored export from <c>next-batch-items-firearms-11.json</c>
/// with its decoded payload explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchElevenUndecodedExportDefinition(
    string PackagePath,
    string ExportName,
    string SchemaError,
    string? DecodedPayload);

/// <summary>
/// Verified firearm item definitions (batch 11) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 41 exports under
/// <c>/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/</c> (34 <c>complete</c> exports
/// and 7 errored/undecoded exports explicitly left <see langword="null"/>).
/// </summary>
public static class ItemsFirearmsBatchElevenCatalog
{
    private const string FirearmsNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms";
    private const string FirearmsDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms";
    private const string AscendedNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended";
    private const string AscendedDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended";
    private const string AscendedUpgradesNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades";
    private const string AscendedUpgradesDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades";
    private const string InventoryNs = "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory";
    private const string ModifiersNs = "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers";
    private const string HeavyAmmoIcon = "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy.T_UI_Ammo_Heavy";
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 6 extracted <c>DA_Persistence_*</c> definitions in batch 11.</summary>
    public static ImmutableArray<FirearmBatchElevenPersistenceDefinition> PersistenceAssets { get; } = [
        new FirearmBatchElevenPersistenceDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_Persistence_HandCannon_SingleAction_01", "DA_Persistence_HandCannon_SingleAction_01", "Online.Item.Weapon.Rifle.HandCannon_01", -1945077813),
        new FirearmBatchElevenPersistenceDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_Persistence_ItemSkinSlot_HandCannonSingleAction01", "DA_Persistence_ItemSkinSlot_HandCannonSingleAction01", "Online.Item.ItemSkinSlot.HandCannonSingleAction01", 928384146),
        new FirearmBatchElevenPersistenceDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Qualities/DA_Persistence_HandCannon_SingleAction_01_T0", "DA_Persistence_HandCannon_SingleAction_01_T0", "Online.Item.Weapon.Rifle.HandCannon_01.0", 1951118983),
        new FirearmBatchElevenPersistenceDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Qualities/DA_Persistence_HandCannon_SingleAction_01_T1", "DA_Persistence_HandCannon_SingleAction_01_T1", "Online.Item.Weapon.Rifle.HandCannon_01.1", -1974459892),
        new FirearmBatchElevenPersistenceDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Qualities/DA_Persistence_HandCannon_SingleAction_01_T2", "DA_Persistence_HandCannon_SingleAction_01_T2", "Online.Item.Weapon.Rifle.HandCannon_01.2", -39940538),
        new FirearmBatchElevenPersistenceDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Qualities/DA_Persistence_HandCannon_SingleAction_01_T3", "DA_Persistence_HandCannon_SingleAction_01_T3", "Online.Item.Weapon.Rifle.HandCannon_01.3", -163859490),
    ];

    /// <summary>All 4 extracted <c>DA_Redirector_*</c> definitions in batch 11.</summary>
    public static ImmutableArray<FirearmBatchElevenRedirectorDefinition> Redirectors { get; } = [
        new FirearmBatchElevenRedirectorDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Qualities/DA_Redirector_HandCannon_SingleAction_01_T0", "DA_Redirector_HandCannon_SingleAction_01_T0", null, null, null),
        new FirearmBatchElevenRedirectorDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Qualities/DA_Redirector_HandCannon_SingleAction_01_T1", "DA_Redirector_HandCannon_SingleAction_01_T1", null, null, 1),
        new FirearmBatchElevenRedirectorDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Qualities/DA_Redirector_HandCannon_SingleAction_01_T2", "DA_Redirector_HandCannon_SingleAction_01_T2", null, null, 2),
        new FirearmBatchElevenRedirectorDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Qualities/DA_Redirector_HandCannon_SingleAction_01_T3", "DA_Redirector_HandCannon_SingleAction_01_T3", null, null, 3),
    ];

    /// <summary>All 7 extracted <c>UIGameplayItemMetaDataItem_*</c> inner exports in batch 11.</summary>
    public static ImmutableArray<FirearmBatchElevenUiMetaDataItemDefinition> UiMetaDataItems { get; } = [
        new FirearmBatchElevenUiMetaDataItemDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Permutations/DA_UIMetaData_HandCannon_SingleAction_01_ProjectileSplitter", "UIGameplayItemMetaDataItem_20", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_HANDCANNON_SINGLEACTION_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_HANDCANNON_SINGLEACTION_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.HandCannon"], HeavyAmmoIcon, "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/T_UI_Icon_HandCannon_SingleAction_01_Ascended_T0.T_UI_Icon_HandCannon_SingleAction_01_Ascended_T0", "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/T_UI_Icon_HandCannon_SingleAction_01_Ascended_Big_T0.T_UI_Icon_HandCannon_SingleAction_01_Ascended_Big_T0", [new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_POSITIVE", null, 18.75, 0), new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 75, 0)]),
        new FirearmBatchElevenUiMetaDataItemDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Permutations/DA_UIMetaData_HandCannon_SingleAction_01_XRounds", "UIGameplayItemMetaDataItem_20", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_HANDCANNON_SINGLEACTION_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_HANDCANNON_SINGLEACTION_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.HandCannon"], HeavyAmmoIcon, "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/T_UI_Icon_HandCannon_SingleAction_01_Ascended_T0.T_UI_Icon_HandCannon_SingleAction_01_Ascended_T0", "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/T_UI_Icon_HandCannon_SingleAction_01_Ascended_Big_T0.T_UI_Icon_HandCannon_SingleAction_01_Ascended_Big_T0", [new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_POSITIVE", null, 18.75, 0), new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 75, 0)]),
        new FirearmBatchElevenUiMetaDataItemDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01", "UIGameplayItemMetaDataItem_20", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_HANDCANNON_SINGLEACTION_01", null, FirearmsDescNs, "ID_ITEMDESC_HANDCANNON_SINGLEACTION_01_SHORT", null, null, null, ["UI.ItemClassification.Category.Firearm.HandCannon"], HeavyAmmoIcon, "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/T_UI_Icon_HandCannon_SingleAction_01_T3.T_UI_Icon_HandCannon_SingleAction_01_T3", "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/T_UI_Icon_HandCannon_SingleAction_01_Big_T3.T_UI_Icon_HandCannon_SingleAction_01_Big_T3", []),
        new FirearmBatchElevenUiMetaDataItemDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01", "UIGameplayItemMetaDataItem_21", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_HANDCANNON_SINGLEACTION_01", null, FirearmsDescNs, "ID_ITEMDESC_HANDCANNON_SINGLEACTION_01_SHORT", null, 3, 1, ["UI.ItemClassification.Category.Firearm.HandCannon"], HeavyAmmoIcon, "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/T_UI_Icon_HandCannon_SingleAction_01_T0.T_UI_Icon_HandCannon_SingleAction_01_T0", "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/T_UI_Icon_HandCannon_SingleAction_01_Big_T0.T_UI_Icon_HandCannon_SingleAction_01_Big_T0", []),
        new FirearmBatchElevenUiMetaDataItemDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01", "UIGameplayItemMetaDataItem_22", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_HANDCANNON_SINGLEACTION_01", null, FirearmsDescNs, "ID_ITEMDESC_HANDCANNON_SINGLEACTION_01_SHORT", null, 3, 2, ["UI.ItemClassification.Category.Firearm.HandCannon"], HeavyAmmoIcon, "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/T_UI_Icon_HandCannon_SingleAction_01_T1.T_UI_Icon_HandCannon_SingleAction_01_T1", "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/T_UI_Icon_HandCannon_SingleAction_01_Big_T1.T_UI_Icon_HandCannon_SingleAction_01_Big_T1", [new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_POSITIVE", null, 6.25, 0), new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 25, 0)]),
        new FirearmBatchElevenUiMetaDataItemDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01", "UIGameplayItemMetaDataItem_23", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_HANDCANNON_SINGLEACTION_01", null, FirearmsDescNs, "ID_ITEMDESC_HANDCANNON_SINGLEACTION_01_SHORT", null, 3, 3, ["UI.ItemClassification.Category.Firearm.HandCannon"], HeavyAmmoIcon, "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/T_UI_Icon_HandCannon_SingleAction_01_T2.T_UI_Icon_HandCannon_SingleAction_01_T2", "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/T_UI_Icon_HandCannon_SingleAction_01_Big_T2.T_UI_Icon_HandCannon_SingleAction_01_Big_T2", [new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_POSITIVE", null, 12.5, 0), new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 50, 0)]),
        new FirearmBatchElevenUiMetaDataItemDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01", "UIGameplayItemMetaDataItem_24", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_HANDCANNON_SINGLEACTION_01", null, FirearmsDescNs, "ID_ITEMDESC_HANDCANNON_SINGLEACTION_01_SHORT", null, 3, 4, ["UI.ItemClassification.Category.Firearm.HandCannon"], HeavyAmmoIcon, "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/T_UI_Icon_HandCannon_SingleAction_01_T3.T_UI_Icon_HandCannon_SingleAction_01_T3", "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/T_UI_Icon_HandCannon_SingleAction_01_Big_T3.T_UI_Icon_HandCannon_SingleAction_01_Big_T3", [new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_POSITIVE", null, 18.75, 0), new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 75, 0)]),
    ];

    /// <summary>All 2 decoded <c>UIFloatingPointStat_*</c> exports in batch 11.</summary>
    public static ImmutableArray<FirearmBatchElevenFloatingPointStatDefinition> FloatingPointStats { get; } = [
        new FirearmBatchElevenFloatingPointStatDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01_Stats", "UIFloatingPointStat_1", 1.5, "ID_STATS_FORMAT_TIME", 1, "ID_STATS_RELOAD_TIME", 357935440),
        new FirearmBatchElevenFloatingPointStatDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01_Stats", "UIFloatingPointStat_2", 820, "ID_STATS_FORMAT_RPM", null, "ID_STATS_FIRE_RATE", 1553116747),
    ];

    /// <summary>All 3 decoded <c>UIProgressBarStat_*</c> exports in batch 11.</summary>
    public static ImmutableArray<FirearmBatchElevenProgressBarStatDefinition> ProgressBarStats { get; } = [
        new FirearmBatchElevenProgressBarStatDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01_Stats", "UIProgressBarStat_1", 4002.44140625, 20000, "ID_STATS_DAMAGE_RANGE", 7023609),
        new FirearmBatchElevenProgressBarStatDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01_Stats", "UIProgressBarStat_2", 2.5103628635406494, 5, "ID_STATS_HANDLING", 1039726891),
        new FirearmBatchElevenProgressBarStatDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01_Stats", "UIProgressBarStat_6", 3.8489503860473633, 10, "ID_STATS_ACCURACY", 1601760706),
    ];

    /// <summary>All 1 decoded <c>UIStatsGroup_*</c> exports in batch 11.</summary>
    public static ImmutableArray<FirearmBatchElevenStatGroupDefinition> StatGroups { get; } = [
        new FirearmBatchElevenStatGroupDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01_Stats", "UIStatsGroup_0", 7),
    ];

    /// <summary>All 1 decoded <c>UIStatsMetaDataItem_*</c> exports in batch 11.</summary>
    public static ImmutableArray<FirearmBatchElevenStatsMetaDataItemDefinition> StatsMetaDataItems { get; } = [
        new FirearmBatchElevenStatsMetaDataItemDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01_Stats", "UIStatsMetaDataItem_4", null, 1),
    ];

    /// <summary>All 2 extracted <c>DA_StatModifiers_*</c> definitions in batch 11.</summary>
    public static ImmutableArray<FirearmBatchElevenStatModifiersDefinition> StatModifiers { get; } = [
        new FirearmBatchElevenStatModifiersDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Upgrades/DA_StatModifiers_HandCannon_SingleAction_01_ProjectileSplitter", "DA_StatModifiers_HandCannon_SingleAction_01_ProjectileSplitter", [new FirearmBatchElevenStatModifierEntryDefinition(0, 2, 0.30000001192092896), new FirearmBatchElevenStatModifierEntryDefinition(1, 0, -1), new FirearmBatchElevenStatModifierEntryDefinition(15, 1, 0.10000002384185791), new FirearmBatchElevenStatModifierEntryDefinition(18, 1, 0.699999988079071), new FirearmBatchElevenStatModifierEntryDefinition(19, 1, 0), new FirearmBatchElevenStatModifierEntryDefinition(21, 0, 0.4000000059604645)]),
        new FirearmBatchElevenStatModifiersDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Upgrades/DA_StatModifiers_HandCannon_SingleAction_01_XRounds", "DA_StatModifiers_HandCannon_SingleAction_01_XRounds", [new FirearmBatchElevenStatModifierEntryDefinition(0, 0, 5), new FirearmBatchElevenStatModifierEntryDefinition(1, 0, -0.25), new FirearmBatchElevenStatModifierEntryDefinition(9, 1, 1.2999999523162842), new FirearmBatchElevenStatModifierEntryDefinition(10, 1, 1.2999999523162842), new FirearmBatchElevenStatModifierEntryDefinition(24, 1, 0.5)]),
    ];

    /// <summary>All 3 extracted <c>DA_Upgrade_*</c> definitions in batch 11.</summary>
    public static ImmutableArray<FirearmBatchElevenUpgradeDefinition> Upgrades { get; } = [
        new FirearmBatchElevenUpgradeDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Upgrades/DA_Upgrade_HandCannon_SingleAction_01_Ascended", "DA_Upgrade_HandCannon_SingleAction_01_Ascended", null, InventoryNs, "ID_INVENTORY_ITEM_TOOLTIP_AMPLIFIED_DURABILITY_TITLE", null, InventoryNs, "ID_INVENTORY_AMPLIFIED_DURABILITY_INFO", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_Amplified.T_UI_Icon_Upgrade_Amplified", true, ["/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Upgrades/DA_Upgrade_HandCannon_SingleAction_01_XRounds.DA_Upgrade_HandCannon_SingleAction_01_XRounds", "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Upgrades/DA_Upgrade_HandCannon_SingleAction_01_ProjectileSplitter.DA_Upgrade_HandCannon_SingleAction_01_ProjectileSplitter"], []),
        new FirearmBatchElevenUpgradeDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Upgrades/DA_Upgrade_HandCannon_SingleAction_01_ProjectileSplitter", "DA_Upgrade_HandCannon_SingleAction_01_ProjectileSplitter", null, AscendedUpgradesNameNs, "ST_ITEMNAME_ACSENDEDUPGRADE_PROJECTILESPLITTER", null, AscendedUpgradesDescNs, "ST_ITEMDESC_ACSENDEDUPGRADE_PROJECTILESPLITTER", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_ProjectileSplitter.T_UI_Icon_Upgrade_ProjectileSplitter", null, [], [new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_PROJECTILESPERSHOT_POSITIVE", null, 3, 0), new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_BASEDISPERSION_POSITIVE", null, 30, 1), new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_POSITIVE", null, 90, 0), new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_ZOOMDISPERSIONSCALE_NEGATIVE", null, 40, 1), new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_DAMAGE_NEGATIVE", null, 70, 1), new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_HEADSHOTMULTIPLIER_NEGATIVE", null, 40, 1)]),
        new FirearmBatchElevenUpgradeDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Upgrades/DA_Upgrade_HandCannon_SingleAction_01_XRounds", "DA_Upgrade_HandCannon_SingleAction_01_XRounds", null, AscendedUpgradesNameNs, "ST_ITEMNAME_ACSENDEDUPGRADE_XROUNDS", null, AscendedUpgradesDescNs, "ST_ITEMDESC_ACSENDEDUPGRADE_XROUNDS", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_ExplosiveRounds.T_UI_Icon_Upgrade_ExplosiveRounds", null, [], [new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_DAMAGEFLAT_POSITIVE", null, 5, 0), new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_ARCARMORDAMAGE_POSITIVE", null, 33, 0), new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_HEADSHOTMULTIPLIER_NEGATIVE", null, 10, 1), new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_VERTICALRECOIL_NEGATIVE", null, 30, 1), new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_HORIZONTALRECOIL_NEGATIVE", null, 30, 1), new FirearmBatchElevenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIREPOWER_NEGATIVE", null, 50, 1)]),
    ];

    /// <summary>All 1 extracted <c>DA_Visual_Upgrade_*</c> definitions in batch 11.</summary>
    public static ImmutableArray<FirearmBatchElevenVisualUpgradeDefinition> VisualUpgrades { get; } = [
        new FirearmBatchElevenVisualUpgradeDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Upgrades/DA_Visual_Upgrade_HandCannon_SingleAction_01_ProjectileSplitter", "DA_Visual_Upgrade_HandCannon_SingleAction_01_ProjectileSplitter", true, ["[MuzzlePitch, 0,7]", "[MuzzleAmp, 2]"]),
    ];

    /// <summary>All 1 extracted <c>DA_DispersionState_*</c> definitions in batch 11.</summary>
    public static ImmutableArray<FirearmBatchElevenDispersionStateDefinition> DispersionStates { get; } = [
        new FirearmBatchElevenDispersionStateDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_DispersionState_HandCannon_SingleAction_01", "DA_DispersionState_HandCannon_SingleAction_01", 6, 4, 10, 0.15000000596046448, 3.75, 0.25, 1.2, 0.8, null, null, 6, 1, 0.2),
    ];

    /// <summary>All 1 extracted <c>DA_ItemSkinSlot_*</c> definitions in batch 11.</summary>
    public static ImmutableArray<FirearmBatchElevenSkinSlotDefinition> SkinSlots { get; } = [
        new FirearmBatchElevenSkinSlotDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_ItemSkinSlot_HandCannonSingleAction01", "DA_ItemSkinSlot_HandCannonSingleAction01", null, ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.HandCannonSingleAction01", "Online.Release.2.0"], 2),
    ];

    /// <summary>All 1 extracted <c>DA_RecoilProfile_*</c> definitions in batch 11.</summary>
    public static ImmutableArray<FirearmBatchElevenRecoilProfileDefinition> RecoilProfiles { get; } = [
        new FirearmBatchElevenRecoilProfileDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_RecoilProfile_HandCannon_SingleAction_01", "DA_RecoilProfile_HandCannon_SingleAction_01", 6, -1, 0.800000011920929, 0.3, null, null, [3, 3]),
    ];

    /// <summary>All 1 extracted <c>DA_WeaponAnimations_*</c> definitions in batch 11.</summary>
    public static ImmutableArray<FirearmBatchElevenWeaponAnimationDefinition> WeaponAnimations { get; } = [
        new FirearmBatchElevenWeaponAnimationDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_WeaponAnimations_HandCannon_SingleAction_01", "DA_WeaponAnimations_HandCannon_SingleAction_01", 0.775, true, 0.775, true, 3, 3, 3, 3),
    ];

    /// <summary>All 7 undecoded/errored exports recorded explicitly as <see langword="null"/>.</summary>
    public static ImmutableArray<FirearmBatchElevenUndecodedExportDefinition> UndecodedExports { get; } = [
        new FirearmBatchElevenUndecodedExportDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Permutations/DA_UIMetaData_HandCannon_SingleAction_01_ProjectileSplitter", "DA_UIMetaData_HandCannon_SingleAction_01_ProjectileSplitter", UiMetaDataError, null),
        new FirearmBatchElevenUndecodedExportDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Permutations/DA_UIMetaData_HandCannon_SingleAction_01_XRounds", "DA_UIMetaData_HandCannon_SingleAction_01_XRounds", UiMetaDataError, null),
        new FirearmBatchElevenUndecodedExportDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_ItemAnimationContainer_HandCannon_SingleAction_01", "DA_ItemAnimationContainer_HandCannon_SingleAction_01", "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_ItemAnimationContainer_HandCannon_SingleAction_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 2180: Struct BWABlendSettings has no known layout", null),
        new FirearmBatchElevenUndecodedExportDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01", "DA_UIMetaData_HandCannon_SingleAction_01", UiMetaDataError, null),
        new FirearmBatchElevenUndecodedExportDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01_Stats", "UIFloatingPointStat_0", "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01_Stats: UIFloatingPointStat.AttirbuteOverride at offset 2302: String length 1331734580 at offset 2358 is too large", null),
        new FirearmBatchElevenUndecodedExportDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01_Stats", "DA_UIMetaData_HandCannon_SingleAction_01_Stats", UiMetaDataError, null),
        new FirearmBatchElevenUndecodedExportDefinition("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01_Stats", "UIProgressBarStat_0", "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/DA_UIMetaData_HandCannon_SingleAction_01_Stats: UIProgressBarStat.Modifiers at offset 2618: Count -1934671434 at offset 2677 is outside 0..1048576", null),
    ];
}
