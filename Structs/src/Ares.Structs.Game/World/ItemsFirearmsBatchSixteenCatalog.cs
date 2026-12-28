using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a firearm asset extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 16.
/// </summary>
public sealed record FirearmBatchSixteenPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked quality redirector definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 16. Unresolved import references and
/// absent fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSixteenRedirectorDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    string? ActualItem,
    int? QualityLevel);

/// <summary>
/// Verified cooked item effect modifier entry in batch 16. Empty <c>Source</c> strings
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSixteenItemEffectDefinition(
    string TextFormatNamespace,
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue,
    int EffectType);

/// <summary>
/// Verified cooked <c>UIGameplayItemMetaDataItem_*</c> inner export summary extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 16. Undecoded outer <c>UIMetaDataAsset</c>
/// exports, unresolved <c>PersistenceDataAsset</c> references, and absent/empty fields remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSixteenUiMetaDataItemDefinition(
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
    string? FiringModeKey,
    ImmutableArray<FirearmBatchSixteenItemEffectDefinition> ItemEffectData);

/// <summary>
/// Verified cooked dispersion state settings extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 16.
/// </summary>
public sealed record FirearmBatchSixteenDispersionStateDefinition(
    string PackagePath,
    string AssetName,
    int SampleCount,
    double FireDispersionMax,
    double MaxDispersion,
    double MinDispersion,
    double RecoverySpeed,
    bool LinearRecovery,
    double ZoomDispersionScale,
    double ZoomDuration,
    double ZoomRecoveryMultiplier,
    double VelocityDispersionMax,
    double VelocityDispersion,
    double VelocityDispersionRecovery,
    double DispersionPopMax,
    double PopRecoverySpeed);

/// <summary>
/// Verified cooked item skin slot definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 16. Unresolved import references remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSixteenSkinSlotDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked recoil profile settings extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 16. Absent fields remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSixteenRecoilProfileDefinition(
    string PackagePath,
    string AssetName,
    int SampleCount,
    double? RecoverySpeed,
    double? RecoveryDelay,
    double AdsGainMultiplier,
    double LerpSpeed,
    double? ProceduralSwingSpeed,
    ImmutableArray<double>? YawProceduralRange,
    ImmutableArray<double> PitchProceduralRange);

/// <summary>
/// Verified cooked <c>UIFloatingPointStat_*</c> export from
/// <c>DA_UIMetaData_SMG_01_Stats</c> in batch 16. Absent/empty fields remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSixteenFloatingPointStatDefinition(
    string PackagePath,
    string ExportName,
    double StatValue,
    string DefaultFormatNamespace,
    string DefaultFormatKey,
    string? DefaultFormatSource,
    int? CompareMode,
    string StatNameNamespace,
    string StatNameKey,
    string? StatNameSource,
    int PropertyHash);

/// <summary>
/// Verified cooked <c>UIProgressBarStat_*</c> export from
/// <c>DA_UIMetaData_SMG_01_Stats</c> in batch 16. Empty <c>Source</c> strings remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSixteenProgressBarStatDefinition(
    string PackagePath,
    string ExportName,
    double StatValue,
    double StatMaximum,
    string StatNameNamespace,
    string StatNameKey,
    string? StatNameSource,
    int PropertyHash);

/// <summary>
/// Verified cooked <c>UIStatsGroup_0</c> export from <c>DA_UIMetaData_SMG_01_Stats</c> in
/// batch 16.
/// </summary>
public sealed record FirearmBatchSixteenStatsGroupDefinition(
    string PackagePath,
    string ExportName,
    int StatReferenceCount);

/// <summary>
/// Verified cooked <c>UIStatsMetaDataItem_0</c> export from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 16. Unresolved references and absent fields
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSixteenStatsMetaDataItemDefinition(
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int? StatGroupCount);

/// <summary>
/// Records an undecoded or errored export from <c>next-batch-items-firearms-16.json</c>
/// with its decoded payload explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchSixteenUndecodedExportDefinition(
    string PackagePath,
    string ExportName,
    string SchemaError,
    string? DecodedPayload);

/// <summary>
/// Verified firearm item definitions (batch 16) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 45 exports under <c>/Game/Pioneer/Items/Firearms/</c>
/// covering <c>Pistol_Silenced_01_T3</c> redirector, <c>SMG_01</c>, and <c>SMG_LowTier_01</c>
/// (37 <c>complete</c> exports and 8 undecoded/errored exports explicitly left <see langword="null"/>).
/// </summary>
public static class ItemsFirearmsBatchSixteenCatalog
{
    private const string FirearmsNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms";
    private const string FirearmsDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms";
    private const string ModifiersNs = "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers";
    private const string StatsNs = "/Game/Pioneer/UI/Localization/ST_Stats.ST_Stats";
    private const string StatsFormatNs = "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format";
    private const string LightAmmoIcon = "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light.T_UI_Ammo_Light";
    private const string Smg01StatsPackage = "/Game/Pioneer/Items/Firearms/SMG_01/DA_UIMetaData_SMG_01_Stats";
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 8 extracted <c>DA_Persistence_*</c> definitions in batch 16.</summary>
    public static ImmutableArray<FirearmBatchSixteenPersistenceDefinition> PersistenceAssets { get; } = [
        new("/Game/Pioneer/Items/Firearms/SMG_01/DA_Persistence_ItemSkinSlot_SMG01", "DA_Persistence_ItemSkinSlot_SMG01", "Online.Item.ItemSkinSlot.SMG01", 67839673),
        new("/Game/Pioneer/Items/Firearms/SMG_01/DA_Persistence_SMG_01", "DA_Persistence_SMG_01", "Online.Item.Weapon.Rifle.Rifle_SMG_01", 2073022999),
        new("/Game/Pioneer/Items/Firearms/SMG_01/Qualities/DA_Persistence_SMG_01_T0", "DA_Persistence_SMG_01_T0", "Online.Item.Weapon.Rifle.Rifle_SMG_01.0", 637354931),
        new("/Game/Pioneer/Items/Firearms/SMG_01/Qualities/DA_Persistence_SMG_01_T1", "DA_Persistence_SMG_01_T1", "Online.Item.Weapon.Rifle.Rifle_SMG_01.1", 1768889427),
        new("/Game/Pioneer/Items/Firearms/SMG_01/Qualities/DA_Persistence_SMG_01_T2", "DA_Persistence_SMG_01_T2", "Online.Item.Weapon.Rifle.Rifle_SMG_01.2", 708897469),
        new("/Game/Pioneer/Items/Firearms/SMG_01/Qualities/DA_Persistence_SMG_01_T3", "DA_Persistence_SMG_01_T3", "Online.Item.Weapon.Rifle.Rifle_SMG_01.3", -1631078332),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/DA_Persistence_ItemSkinSlot_SMGLowTier01", "DA_Persistence_ItemSkinSlot_SMGLowTier01", "Online.Item.ItemSkinSlot.SMGLowTier01", 1983365204),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/DA_Persistence_SMG_LowTier_01", "DA_Persistence_SMG_LowTier_01", "Online.Item.Weapon.Firearm.SMG.LowTier_01", 235682990),
    ];

    /// <summary>All 5 extracted <c>DA_Redirector_*</c> definitions in batch 16.</summary>
    public static ImmutableArray<FirearmBatchSixteenRedirectorDefinition> Redirectors { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Qualities/DA_Redirector_Pistol_Silenced_01_T3", "DA_Redirector_Pistol_Silenced_01_T3", null, null, 3),
        new("/Game/Pioneer/Items/Firearms/SMG_01/Qualities/DA_Redirector_SMG_01_T0", "DA_Redirector_SMG_01_T0", null, null, null),
        new("/Game/Pioneer/Items/Firearms/SMG_01/Qualities/DA_Redirector_SMG_01_T1", "DA_Redirector_SMG_01_T1", null, null, 1),
        new("/Game/Pioneer/Items/Firearms/SMG_01/Qualities/DA_Redirector_SMG_01_T2", "DA_Redirector_SMG_01_T2", null, null, 2),
        new("/Game/Pioneer/Items/Firearms/SMG_01/Qualities/DA_Redirector_SMG_01_T3", "DA_Redirector_SMG_01_T3", null, null, 3),
    ];

    /// <summary>All 10 extracted <c>UIGameplayItemMetaDataItem_*</c> inner exports in batch 16.</summary>
    public static ImmutableArray<FirearmBatchSixteenUiMetaDataItemDefinition> UiMetaDataItems { get; } = [
        new("/Game/Pioneer/Items/Firearms/SMG_01/DA_UIMetaData_SMG_01", "UIGameplayItemMetaDataItem_0", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_SMG_01", null, FirearmsDescNs, "ID_ITEMDESC_SMG_01_SHORT", null, null, null, ["UI.ItemClassification.Category.Firearm.SMG"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/SMG_01/T_UI_Icon_SMG_01_T3.T_UI_Icon_SMG_01_T3", "/Game/Pioneer/Items/Firearms/SMG_01/T_UI_Icon_SMG_01_Big_A_T3.T_UI_Icon_SMG_01_Big_A_T3", null, []),
        new("/Game/Pioneer/Items/Firearms/SMG_01/DA_UIMetaData_SMG_01", "UIGameplayItemMetaDataItem_1", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_SMG_01", null, FirearmsDescNs, "ID_ITEMDESC_SMG_01_SHORT", null, 4, 1, ["UI.ItemClassification.Category.Firearm.SMG"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/SMG_01/T_UI_Icon_SMG_01_T0.T_UI_Icon_SMG_01_T0", "/Game/Pioneer/Items/Firearms/SMG_01/T_UI_Icon_SMG_01_Big_A_T0.T_UI_Icon_SMG_01_Big_A_T0", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", []),
        new("/Game/Pioneer/Items/Firearms/SMG_01/DA_UIMetaData_SMG_01", "UIGameplayItemMetaDataItem_2", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_SMG_01", null, FirearmsDescNs, "ID_ITEMDESC_SMG_01_SHORT", null, 4, 2, ["UI.ItemClassification.Category.Firearm.SMG"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/SMG_01/T_UI_Icon_SMG_01_T1.T_UI_Icon_SMG_01_T1", "/Game/Pioneer/Items/Firearms/SMG_01/T_UI_Icon_SMG_01_Big_A_T1.T_UI_Icon_SMG_01_Big_A_T1", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIREDISPERSIONMAX_POSITIVE", null, 15, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_HORIZONTALRECOIL_POSITIVE", null, 15, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 13, 0)]),
        new("/Game/Pioneer/Items/Firearms/SMG_01/DA_UIMetaData_SMG_01", "UIGameplayItemMetaDataItem_3", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_SMG_01", null, FirearmsDescNs, "ID_ITEMDESC_SMG_01_SHORT", null, 4, 3, ["UI.ItemClassification.Category.Firearm.SMG"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/SMG_01/T_UI_Icon_SMG_01_T2.T_UI_Icon_SMG_01_T2", "/Game/Pioneer/Items/Firearms/SMG_01/T_UI_Icon_SMG_01_Big_A_T2.T_UI_Icon_SMG_01_Big_A_T2", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIREDISPERSIONMAX_POSITIVE", null, 30, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_HORIZONTALRECOIL_POSITIVE", null, 30, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 26, 0)]),
        new("/Game/Pioneer/Items/Firearms/SMG_01/DA_UIMetaData_SMG_01", "UIGameplayItemMetaDataItem_4", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_SMG_01", null, FirearmsDescNs, "ID_ITEMDESC_SMG_01_SHORT", null, 4, 4, ["UI.ItemClassification.Category.Firearm.SMG"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/SMG_01/T_UI_Icon_SMG_01_T3.T_UI_Icon_SMG_01_T3", "/Game/Pioneer/Items/Firearms/SMG_01/T_UI_Icon_SMG_01_Big_A_T3.T_UI_Icon_SMG_01_Big_A_T3", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIREDISPERSIONMAX_POSITIVE", null, 45, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_HORIZONTALRECOIL_POSITIVE", null, 45, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 40, 0)]),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/DA_UIMetaData_SMG_LowTier_01", "UIGameplayItemMetaDataItem_1", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_SMG_LOWTIER_01", null, FirearmsDescNs, "ID_ITEMDESC_SMG_LOWTIER_01_SHORT", null, null, null, ["UI.ItemClassification.Category.Firearm.SMG"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/SMG_LowTier_01/T_UI_Icon_SMG_LowTier_01_T3.T_UI_Icon_SMG_LowTier_01_T3", "/Game/Pioneer/Items/Firearms/SMG_LowTier_01/T_UI_Icon_SMG_LowTier_01_Big_A_T3.T_UI_Icon_SMG_LowTier_01_Big_A_T3", null, []),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/DA_UIMetaData_SMG_LowTier_01", "UIGameplayItemMetaDataItem_76", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_SMG_LOWTIER_01", null, FirearmsDescNs, "ID_ITEMDESC_SMG_LOWTIER_01_SHORT", null, 1, 1, ["UI.ItemClassification.Category.Firearm.SMG"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/SMG_LowTier_01/T_UI_Icon_SMG_LowTier_01_T0.T_UI_Icon_SMG_LowTier_01_T0", "/Game/Pioneer/Items/Firearms/SMG_LowTier_01/T_UI_Icon_SMG_LowTier_01_Big_A_T0.T_UI_Icon_SMG_LowTier_01_Big_A_T0", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", []),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/DA_UIMetaData_SMG_LowTier_01", "UIGameplayItemMetaDataItem_83", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_SMG_LOWTIER_01", null, FirearmsDescNs, "ID_ITEMDESC_SMG_LOWTIER_01_SHORT", null, 1, 2, ["UI.ItemClassification.Category.Firearm.SMG"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/SMG_LowTier_01/T_UI_Icon_SMG_LowTier_01_T1.T_UI_Icon_SMG_LowTier_01_T1", "/Game/Pioneer/Items/Firearms/SMG_LowTier_01/T_UI_Icon_SMG_LowTier_01_Big_A_T1.T_UI_Icon_SMG_LowTier_01_Big_A_T1", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_HORIZONTALRECOIL_POSITIVE", null, 16.6, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 16.6, 0)]),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/DA_UIMetaData_SMG_LowTier_01", "UIGameplayItemMetaDataItem_90", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_SMG_LOWTIER_01", null, FirearmsDescNs, "ID_ITEMDESC_SMG_LOWTIER_01_SHORT", null, 1, 3, ["UI.ItemClassification.Category.Firearm.SMG"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/SMG_LowTier_01/T_UI_Icon_SMG_LowTier_01_T2.T_UI_Icon_SMG_LowTier_01_T2", "/Game/Pioneer/Items/Firearms/SMG_LowTier_01/T_UI_Icon_SMG_LowTier_01_Big_A_T2.T_UI_Icon_SMG_LowTier_01_Big_A_T2", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_HORIZONTALRECOIL_POSITIVE", null, 33.3, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 33.3, 0)]),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/DA_UIMetaData_SMG_LowTier_01", "UIGameplayItemMetaDataItem_97", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_SMG_LOWTIER_01", null, FirearmsDescNs, "ID_ITEMDESC_SMG_LOWTIER_01_SHORT", null, 1, 4, ["UI.ItemClassification.Category.Firearm.SMG"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/SMG_LowTier_01/T_UI_Icon_SMG_LowTier_01_T3.T_UI_Icon_SMG_LowTier_01_T3", "/Game/Pioneer/Items/Firearms/SMG_LowTier_01/T_UI_Icon_SMG_LowTier_01_Big_A_T3.T_UI_Icon_SMG_LowTier_01_Big_A_T3", "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_HORIZONTALRECOIL_POSITIVE", null, 50, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 50, 0)]),
    ];

    /// <summary>All 2 extracted <c>DA_DispersionState_*</c> definitions in batch 16.</summary>
    public static ImmutableArray<FirearmBatchSixteenDispersionStateDefinition> DispersionStates { get; } = [
        new("/Game/Pioneer/Items/Firearms/SMG_01/DA_DispersionState_SMG_01", "DA_DispersionState_SMG_01", 30, 2.5, 8, 0.3, 3.2, true, 0.6000000238418579, 1.2, 0.7, 1.5, 0.9, 10, 0.1, 0.05),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/DA_DispersionState_SMG_LowTier_01", "DA_DispersionState_SMG_LowTier_01", 20, 2, 7, 0.10000000149011612, 3, true, 0.6000000238418579, 1.1, 0.65, 2, 1.5, 8, 0.1, 0.05),
    ];

    /// <summary>All 2 extracted <c>DA_ItemSkinSlot_*</c> definitions in batch 16.</summary>
    public static ImmutableArray<FirearmBatchSixteenSkinSlotDefinition> SkinSlots { get; } = [
        new("/Game/Pioneer/Items/Firearms/SMG_01/DA_ItemSkinSlot_SMG01", "DA_ItemSkinSlot_SMG01", null, ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.SMG01", "Online.Release.2.0"], 2),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/DA_ItemSkinSlot_SMGLowTier01", "DA_ItemSkinSlot_SMGLowTier01", null, ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.SMGLowTier01", "Online.Release.2.0"], 2),
    ];

    /// <summary>All 2 extracted <c>DA_RecoilProfile_*</c> definitions in batch 16.</summary>
    public static ImmutableArray<FirearmBatchSixteenRecoilProfileDefinition> RecoilProfiles { get; } = [
        new("/Game/Pioneer/Items/Firearms/SMG_01/DA_RecoilProfile_SMG_01", "DA_RecoilProfile_SMG_01", 26, null, null, 0.85, 0.25, null, null, [0.10000000149011612, 0.30000001192092896]),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/DA_RecoilProfile_SMG_LowTier_01", "DA_RecoilProfile_SMG_LowTier_01", 20, 0.7, null, 0.6, 0.4, null, null, [0.10000000149011612, 0.30000001192092896]),
    ];

    /// <summary>All 2 decoded <c>UIFloatingPointStat_*</c> exports in batch 16.</summary>
    public static ImmutableArray<FirearmBatchSixteenFloatingPointStatDefinition> FloatingPointStats { get; } = [
        new(Smg01StatsPackage, "UIFloatingPointStat_1", 1.5, StatsFormatNs, "ID_STATS_FORMAT_TIME", null, 1, StatsNs, "ID_STATS_RELOAD_TIME", null, 357935440),
        new(Smg01StatsPackage, "UIFloatingPointStat_2", 820, StatsFormatNs, "ID_STATS_FORMAT_RPM", null, null, StatsNs, "ID_STATS_FIRE_RATE", null, 1553116747),
    ];

    /// <summary>All 3 decoded <c>UIProgressBarStat_*</c> exports in batch 16.</summary>
    public static ImmutableArray<FirearmBatchSixteenProgressBarStatDefinition> ProgressBarStats { get; } = [
        new(Smg01StatsPackage, "UIProgressBarStat_1", 4002.44140625, 20000, StatsNs, "ID_STATS_DAMAGE_RANGE", null, 7023609),
        new(Smg01StatsPackage, "UIProgressBarStat_2", 2.5103628635406494, 5, StatsNs, "ID_STATS_HANDLING", null, 1039726891),
        new(Smg01StatsPackage, "UIProgressBarStat_6", 3.8489503860473633, 10, StatsNs, "ID_STATS_ACCURACY", null, 1601760706),
    ];

    /// <summary>All 1 decoded <c>UIStatsGroup_*</c> exports in batch 16.</summary>
    public static ImmutableArray<FirearmBatchSixteenStatsGroupDefinition> StatsGroups { get; } = [
        new(Smg01StatsPackage, "UIStatsGroup_0", 7),
    ];

    /// <summary>All 2 decoded <c>UIStatsMetaDataItem_*</c> exports in batch 16.</summary>
    public static ImmutableArray<FirearmBatchSixteenStatsMetaDataItemDefinition> StatsMetaDataItems { get; } = [
        new(Smg01StatsPackage, "UIStatsMetaDataItem_0", null, 1),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/DA_UIMetaData_SMG_LowTier_01_Stats", "UIStatsMetaDataItem_0", null, null),
    ];

    /// <summary>All 8 undecoded/errored exports recorded explicitly as <see langword="null"/>.</summary>
    public static ImmutableArray<FirearmBatchSixteenUndecodedExportDefinition> UndecodedExports { get; } = [
        new("/Game/Pioneer/Items/Firearms/SMG_01/DA_ItemAnimationContainer_SMG_01", "DA_ItemAnimationContainer_SMG_01", "/Game/Pioneer/Items/Firearms/SMG_01/DA_ItemAnimationContainer_SMG_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 1544: Struct BWABlendSettings has no known layout", null),
        new("/Game/Pioneer/Items/Firearms/SMG_01/DA_UIMetaData_SMG_01", "DA_UIMetaData_SMG_01", UiMetaDataError, null),
        new(Smg01StatsPackage, "UIFloatingPointStat_0", "/Game/Pioneer/Items/Firearms/SMG_01/DA_UIMetaData_SMG_01_Stats: UIFloatingPointStat.AttirbuteOverride at offset 2206: String length 1331734580 at offset 2262 is too large", null),
        new(Smg01StatsPackage, "DA_UIMetaData_SMG_01_Stats", UiMetaDataError, null),
        new(Smg01StatsPackage, "UIProgressBarStat_0", "/Game/Pioneer/Items/Firearms/SMG_01/DA_UIMetaData_SMG_01_Stats: UIProgressBarStat.Modifiers at offset 2522: Count -1934671434 at offset 2581 is outside 0..1048576", null),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/DA_ItemAnimationContainer_SMG_LowTier_01", "DA_ItemAnimationContainer_SMG_LowTier_01", "/Game/Pioneer/Items/Firearms/SMG_LowTier_01/DA_ItemAnimationContainer_SMG_LowTier_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 1688: Struct BWABlendSettings has no known layout", null),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/DA_UIMetaData_SMG_LowTier_01", "DA_UIMetaData_SMG_LowTier_01", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/SMG_LowTier_01/DA_UIMetaData_SMG_LowTier_01_Stats", "DA_UIMetaData_SMG_LowTier_01_Stats", UiMetaDataError, null),
    ];
}
