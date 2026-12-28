using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a firearm asset extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 13.
/// </summary>
public sealed record FirearmBatchThirteenPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked item effect modifier entry in batch 13. Empty <c>Source</c> strings
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchThirteenItemEffectDefinition(
    string TextFormatNamespace,
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue,
    int EffectType);

/// <summary>
/// Verified cooked <c>UIGameplayItemMetaDataItem_*</c> inner export summary extracted from
/// <c>/Game/Pioneer/Items/Firearms/Pistol_01/</c> in batch 13. Undecoded outer
/// <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> references, and
/// absent/empty fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchThirteenUiMetaDataItemDefinition(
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
    ImmutableArray<FirearmBatchThirteenItemEffectDefinition> ItemEffectData);

/// <summary>
/// Verified cooked <c>DA_Upgrade_*</c> definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Upgrades/</c> in batch 13. Unresolved
/// import references and absent/empty fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchThirteenUpgradeDefinition(
    string PackagePath,
    string AssetName,
    string DisplayNameNamespace,
    string DisplayNameKey,
    string? DisplayNameSource,
    string DescriptionNamespace,
    string DescriptionKey,
    string? DescriptionSource,
    string IconPath,
    bool? IsAscensionNode,
    string? WeaponMod,
    ImmutableArray<string> Children,
    ImmutableArray<FirearmBatchThirteenItemEffectDefinition> ItemEffectData);

/// <summary>
/// Verified cooked dispersion state settings extracted from
/// <c>DA_DispersionState_Pistol_01</c> in batch 13. Absent fields remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchThirteenDispersionStateDefinition(
    string PackagePath,
    string AssetName,
    int SampleCount,
    double FireDispersionMax,
    double MaxDispersion,
    double MinDispersion,
    double RecoverySpeed,
    bool LinearRecovery,
    double ZoomDispersionScale,
    double? ZoomDuration,
    double ZoomRecoveryMultiplier,
    double VelocityDispersionMax,
    double VelocityDispersion,
    double VelocityDispersionRecovery,
    double DispersionPopMax,
    double PopRecoverySpeed);

/// <summary>
/// Verified cooked item animation container settings extracted from
/// <c>DA_ItemAnimationContainer_Pistol_01</c> in batch 13. Unresolved import references
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchThirteenAnimationContainerDefinition(
    string PackagePath,
    string AssetName,
    string? ArchetypeAnimations,
    string? ArchetypeLocoStateAsset,
    double FiringAnimationAlpha,
    string AnimationTag,
    double TransFrequency,
    double TransDamping,
    double TransResponse,
    double TranslationAlpha,
    double RotFrequency,
    double RotResponse);

/// <summary>
/// Verified cooked item skin slot definition extracted from
/// <c>DA_ItemSkinSlot_Pistol01</c> in batch 13. Unresolved import references remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchThirteenSkinSlotDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked recoil profile settings extracted from
/// <c>DA_RecoilProfile_Pistol_01</c> in batch 13. Absent fields remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchThirteenRecoilProfileDefinition(
    string PackagePath,
    string AssetName,
    int SampleCount,
    double? RecoverySpeed,
    double? RecoveryDelay,
    double? AdsGainMultiplier,
    double LerpSpeed,
    double? ProceduralSwingSpeed,
    ImmutableArray<double>? YawProceduralRange,
    ImmutableArray<double> PitchProceduralRange);

/// <summary>
/// Verified cooked <c>UIFloatingPointStat_*</c> export from
/// <c>DA_UIMetaData_Pistol_01_Stats</c> in batch 13. Absent/empty fields remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchThirteenFloatingPointStatDefinition(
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
/// <c>DA_UIMetaData_Pistol_01_Stats</c> in batch 13. Empty <c>Source</c> strings remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchThirteenProgressBarStatDefinition(
    string PackagePath,
    string ExportName,
    double StatValue,
    double StatMaximum,
    string StatNameNamespace,
    string StatNameKey,
    string? StatNameSource,
    int PropertyHash);

/// <summary>
/// Verified cooked <c>UIStatsGroup_0</c> export from <c>DA_UIMetaData_Pistol_01_Stats</c>
/// in batch 13.
/// </summary>
public sealed record FirearmBatchThirteenStatsGroupDefinition(
    string PackagePath,
    string ExportName,
    int StatReferenceCount);

/// <summary>
/// Verified cooked <c>UIStatsMetaDataItem_0</c> export from
/// <c>DA_UIMetaData_Pistol_01_Stats</c> in batch 13. Unresolved references remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchThirteenStatsMetaDataItemDefinition(
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    int StatGroupCount);

/// <summary>
/// Records an undecoded or errored export from <c>next-batch-items-firearms-13.json</c>
/// with its decoded payload explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchThirteenUndecodedExportDefinition(
    string PackagePath,
    string ExportName,
    string SchemaError,
    string? DecodedPayload);

/// <summary>
/// Verified firearm item definitions (batch 13) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 46 exports under <c>/Game/Pioneer/Items/Firearms/</c>
/// covering <c>Pistol_01/</c> and <c>Pistol_01/Ascended/</c> (35 <c>complete</c> exports
/// and 11 errored/undecoded exports explicitly left <see langword="null"/>).
/// </summary>
public static class ItemsFirearmsBatchThirteenCatalog
{
    private const string FirearmsNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms";
    private const string FirearmsDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms";
    private const string AscendedNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended";
    private const string AscendedDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended";
    private const string AscendedUpgradeNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades";
    private const string AscendedUpgradeDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades";
    private const string InventoryNs = "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory";
    private const string ModifiersNs = "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers";
    private const string StatsNs = "/Game/Pioneer/UI/Localization/ST_Stats.ST_Stats";
    private const string StatsFormatNs = "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format";
    private const string LightAmmoIcon = "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light.T_UI_Ammo_Light";
    private const string AscendedIcon = "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/T_UI_Icon_Pistol_01_Ascended_T0.T_UI_Icon_Pistol_01_Ascended_T0";
    private const string AscendedBigIcon = "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/T_UI_Icon_Pistol_01_Ascended_BigIcon_T0.T_UI_Icon_Pistol_01_Ascended_BigIcon_T0";
    private const string PistolStatsPackage = "/Game/Pioneer/Items/Firearms/Pistol_01/DA_UIMetaData_Pistol_01_Stats";
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 7 extracted <c>DA_Persistence_*</c> definitions in batch 13.</summary>
    public static ImmutableArray<FirearmBatchThirteenPersistenceDefinition> PersistenceAssets { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_Persistence_Pistol_01_FullAuto", "DA_Persistence_Pistol_01_FullAuto", "Online.Item.Weapon.Rifle.Pistol_01.Ascended.FullAuto", 2080959971),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_Persistence_Pistol_01_FullAuto_SprintShooting", "DA_Persistence_Pistol_01_FullAuto_SprintShooting", "Online.Item.Weapon.Rifle.Pistol_01.Ascended.FullAuto_SprintShooting", -908419085),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_Persistence_Pistol_01_SprintShooting", "DA_Persistence_Pistol_01_SprintShooting", "Online.Item.Weapon.Rifle.Pistol_01.Ascended.SprintShooting", 605473838),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/DA_Persistence_ItemSkinSlot_Pistol01", "DA_Persistence_ItemSkinSlot_Pistol01", "Online.Item.ItemSkinSlot.Pistol01", 1563998477),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/DA_Persistence_Pistol_01", "DA_Persistence_Pistol_01", "Online.Item.Weapon.Rifle.Pistol_01", -1369397808),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Qualities/DA_Persistence_Pistol_01_T0", "DA_Persistence_Pistol_01_T0", "Online.Item.Weapon.Rifle.Pistol_01.0", -1921925959),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Qualities/DA_Persistence_Pistol_01_T1", "DA_Persistence_Pistol_01_T1", "Online.Item.Weapon.Rifle.Pistol_01.1", -2054621793),
    ];

    /// <summary>All 12 extracted <c>UIGameplayItemMetaDataItem_*</c> inner exports in batch 13.</summary>
    public static ImmutableArray<FirearmBatchThirteenUiMetaDataItemDefinition> UiMetaDataItems { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_UIMetaData_Pistol_01_Burst", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_PISTOL_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_PISTOL_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, AscendedIcon, AscendedBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_3ROUNDBURST", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 50, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_UIMetaData_Pistol_01_Burst_IncreasedBurst", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_PISTOL_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_PISTOL_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, AscendedIcon, AscendedBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_5ROUNDBURST", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 50, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_UIMetaData_Pistol_01_Burst_IncreasedBurst_SprintShooting", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_PISTOL_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_PISTOL_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, AscendedIcon, AscendedBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_5ROUNDBURST", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 50, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_UIMetaData_Pistol_01_Burst_SprintShooting", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_PISTOL_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_PISTOL_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, AscendedIcon, AscendedBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_3ROUNDBURST", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 50, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_UIMetaData_Pistol_01_FullAuto", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_PISTOL_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_PISTOL_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, AscendedIcon, AscendedBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 50, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_UIMetaData_Pistol_01_FullAuto_SprintShooting", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_PISTOL_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_PISTOL_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, AscendedIcon, AscendedBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_FULLYAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 50, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_UIMetaData_Pistol_01_SprintShooting", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_PISTOL_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_PISTOL_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, AscendedIcon, AscendedBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 50, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/DA_UIMetaData_Pistol_01", "UIGameplayItemMetaDataItem_0", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_PISTOL_01", null, FirearmsDescNs, "ID_ITEMDESC_PISTOL_01_SHORT", null, null, null, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/Pistol_01/T_UI_Icon_Pistol_01_T3.T_UI_Icon_Pistol_01_T3", "/Game/Pioneer/Items/Firearms/Pistol_01/T_UI_Icon_Pistol_01_BigIcon_T3.T_UI_Icon_Pistol_01_BigIcon_T3", null, []),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/DA_UIMetaData_Pistol_01", "UIGameplayItemMetaDataItem_1", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_PISTOL_01", null, FirearmsDescNs, "ID_ITEMDESC_PISTOL_01_SHORT", null, 2, 4, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/Pistol_01/T_UI_Icon_Pistol_01_T3.T_UI_Icon_Pistol_01_T3", "/Game/Pioneer/Items/Firearms/Pistol_01/T_UI_Icon_Pistol_01_BigIcon_T3.T_UI_Icon_Pistol_01_BigIcon_T3", "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 50, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/DA_UIMetaData_Pistol_01", "UIGameplayItemMetaDataItem_2", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_PISTOL_01", null, FirearmsDescNs, "ID_ITEMDESC_PISTOL_01_SHORT", null, 2, 3, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/Pistol_01/T_UI_Icon_Pistol_01_T2.T_UI_Icon_Pistol_01_T2", "/Game/Pioneer/Items/Firearms/Pistol_01/T_UI_Icon_Pistol_01_BigIcon_T2.T_UI_Icon_Pistol_01_BigIcon_T2", "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 33.3, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/DA_UIMetaData_Pistol_01", "UIGameplayItemMetaDataItem_3", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_PISTOL_01", null, FirearmsDescNs, "ID_ITEMDESC_PISTOL_01_SHORT", null, 2, 2, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/Pistol_01/T_UI_Icon_Pistol_01_T1.T_UI_Icon_Pistol_01_T1", "/Game/Pioneer/Items/Firearms/Pistol_01/T_UI_Icon_Pistol_01_BigIcon_T1.T_UI_Icon_Pistol_01_BigIcon_T1", "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 16.6, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/DA_UIMetaData_Pistol_01", "UIGameplayItemMetaDataItem_4", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_PISTOL_01", null, FirearmsDescNs, "ID_ITEMDESC_PISTOL_01_SHORT", null, 2, 1, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/Pistol_01/T_UI_Icon_Pistol_01_T0.T_UI_Icon_Pistol_01_T0", "/Game/Pioneer/Items/Firearms/Pistol_01/T_UI_Icon_Pistol_01_BigIcon_T0.T_UI_Icon_Pistol_01_BigIcon_T0", "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", []),
    ];

    /// <summary>All 5 extracted <c>DA_Upgrade_*</c> definitions in batch 13.</summary>
    public static ImmutableArray<FirearmBatchThirteenUpgradeDefinition> Upgrades { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Upgrades/DA_Upgrade_Pistol_01_Ascended", "DA_Upgrade_Pistol_01_Ascended", InventoryNs, "ID_INVENTORY_ITEM_TOOLTIP_AMPLIFIED_DURABILITY_TITLE", null, InventoryNs, "ID_INVENTORY_AMPLIFIED_DURABILITY_INFO", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_Amplified.T_UI_Icon_Upgrade_Amplified", true, null, ["/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Upgrades/DA_Upgrade_Pistol_01_Burst.DA_Upgrade_Pistol_01_Burst", "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Upgrades/DA_Upgrade_Pistol_01_FullAuto.DA_Upgrade_Pistol_01_FullAuto", "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Upgrades/DA_Upgrade_Pistol_01_SprintShooting.DA_Upgrade_Pistol_01_SprintShooting"], []),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Upgrades/DA_Upgrade_Pistol_01_Burst", "DA_Upgrade_Pistol_01_Burst", AscendedUpgradeNameNs, "ST_ITEMNAME_ACSENDEDUPGRADE_BURSTFIRE", null, AscendedUpgradeDescNs, "ST_ITEMDESC_ACSENDEDUPGRADE_BURSTFIRE", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_Burst_03.T_UI_Icon_Upgrade_Burst_03", null, null, ["/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Upgrades/DA_Upgrade_Pistol_01_IncreasedBurst.DA_Upgrade_Pistol_01_IncreasedBurst"], [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_BURSTSIZE_POSITIVE", null, 2, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Upgrades/DA_Upgrade_Pistol_01_FullAuto", "DA_Upgrade_Pistol_01_FullAuto", AscendedUpgradeNameNs, "ST_ITEMNAME_ACSENDEDUPGRADE_FULLAUTO", null, AscendedUpgradeDescNs, "ST_ITEMDESC_ACSENDEDUPGRADE_FULLAUTO", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_FullAuto.T_UI_Icon_Upgrade_FullAuto", null, null, [], [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 60, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_DAMAGEFLAT_NEGATIVE", null, 2, 1), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_HEADSHOTMULTIPLIER_NEGATIVE", null, 60, 1), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_VERTICALRECOIL_NEGATIVE", null, 50, 1), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_HORIZONTALRECOIL_NEGATIVE", null, 50, 1), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_NEGATIVE", null, 100, 1), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_BASEDISPERSION_NEGATIVE", null, 50, 1), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_ZOOMDISPERSIONSCALE_NEGATIVE", null, 50, 1)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Upgrades/DA_Upgrade_Pistol_01_IncreasedBurst", "DA_Upgrade_Pistol_01_IncreasedBurst", AscendedUpgradeNameNs, "ST_ITEMNAME_ACSENDEDUPGRADE_INCREASEDBURST", null, AscendedUpgradeDescNs, "ST_ITEMDESC_ACSENDEDUPGRADE_INCREASEDBURST", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_IncreasedBurst_plus.T_UI_Icon_Upgrade_IncreasedBurst_plus", null, null, [], [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_BURSTSIZE_POSITIVE", null, 2, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_CLIPSIZE_POSITIVE", null, 3, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Upgrades/DA_Upgrade_Pistol_01_SprintShooting", "DA_Upgrade_Pistol_01_SprintShooting", AscendedUpgradeNameNs, "ST_ITEMNAME_ACSENDEDUPGRADE_SPRINTSHOOTING", null, AscendedUpgradeDescNs, "ST_ITEMDESC_ACSENDEDUPGRADE_SPRINTSHOOTING", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_SprintShooting.T_UI_Icon_Upgrade_SprintShooting", null, null, [], []),
    ];

    /// <summary>All 1 extracted <c>DA_DispersionState_*</c> definitions in batch 13.</summary>
    public static ImmutableArray<FirearmBatchThirteenDispersionStateDefinition> DispersionStates { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_01/DA_DispersionState_Pistol_01", "DA_DispersionState_Pistol_01", 12, 2, 10, 0.1, 2, true, 0.5, null, 0.6, 2, 1.5, 10, 0.15, 0.05),
    ];

    /// <summary>All 1 extracted <c>DA_ItemAnimationContainer_*</c> definitions in batch 13.</summary>
    public static ImmutableArray<FirearmBatchThirteenAnimationContainerDefinition> ItemAnimationContainers { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_01/DA_ItemAnimationContainer_Pistol_01", "DA_ItemAnimationContainer_Pistol_01", null, null, 1, "Animation.Item.Weapon.Firearm.Pistol", 3, 0.95, 0.6, 0.5, 7, -1.5),
    ];

    /// <summary>All 1 extracted <c>DA_ItemSkinSlot_*</c> definitions in batch 13.</summary>
    public static ImmutableArray<FirearmBatchThirteenSkinSlotDefinition> SkinSlots { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_01/DA_ItemSkinSlot_Pistol01", "DA_ItemSkinSlot_Pistol01", null, ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.Pistol01", "Online.Release.2.0"], 2),
    ];

    /// <summary>All 1 extracted <c>DA_RecoilProfile_*</c> definitions in batch 13.</summary>
    public static ImmutableArray<FirearmBatchThirteenRecoilProfileDefinition> RecoilProfiles { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_01/DA_RecoilProfile_Pistol_01", "DA_RecoilProfile_Pistol_01", 12, null, null, null, 0.375, null, null, [0.20000000298023224, 0.5]),
    ];

    /// <summary>All 2 decoded <c>UIFloatingPointStat_*</c> exports in batch 13.</summary>
    public static ImmutableArray<FirearmBatchThirteenFloatingPointStatDefinition> FloatingPointStats { get; } = [
        new(PistolStatsPackage, "UIFloatingPointStat_1", 1.5, StatsFormatNs, "ID_STATS_FORMAT_TIME", null, 1, StatsNs, "ID_STATS_RELOAD_TIME", null, 357935440),
        new(PistolStatsPackage, "UIFloatingPointStat_2", 820, StatsFormatNs, "ID_STATS_FORMAT_RPM", null, null, StatsNs, "ID_STATS_FIRE_RATE", null, 1553116747),
    ];

    /// <summary>All 3 decoded <c>UIProgressBarStat_*</c> exports in batch 13.</summary>
    public static ImmutableArray<FirearmBatchThirteenProgressBarStatDefinition> ProgressBarStats { get; } = [
        new(PistolStatsPackage, "UIProgressBarStat_1", 4002.44140625, 20000, StatsNs, "ID_STATS_DAMAGE_RANGE", null, 7023609),
        new(PistolStatsPackage, "UIProgressBarStat_2", 2.5103628635406494, 5, StatsNs, "ID_STATS_HANDLING", null, 1039726891),
        new(PistolStatsPackage, "UIProgressBarStat_6", 3.8489503860473633, 10, StatsNs, "ID_STATS_ACCURACY", null, 1601760706),
    ];

    /// <summary>All 1 decoded <c>UIStatsGroup_*</c> exports in batch 13.</summary>
    public static ImmutableArray<FirearmBatchThirteenStatsGroupDefinition> StatsGroups { get; } = [
        new(PistolStatsPackage, "UIStatsGroup_0", 7),
    ];

    /// <summary>All 1 decoded <c>UIStatsMetaDataItem_*</c> exports in batch 13.</summary>
    public static ImmutableArray<FirearmBatchThirteenStatsMetaDataItemDefinition> StatsMetaDataItems { get; } = [
        new(PistolStatsPackage, "UIStatsMetaDataItem_0", null, 1),
    ];

    /// <summary>All 11 undecoded/errored exports recorded explicitly as <see langword="null"/>.</summary>
    public static ImmutableArray<FirearmBatchThirteenUndecodedExportDefinition> UndecodedExports { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_UIMetaData_Pistol_01_Burst", "DA_UIMetaData_Pistol_01_Burst", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_UIMetaData_Pistol_01_Burst_IncreasedBurst", "DA_UIMetaData_Pistol_01_Burst_IncreasedBurst", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_UIMetaData_Pistol_01_Burst_IncreasedBurst_SprintShooting", "DA_UIMetaData_Pistol_01_Burst_IncreasedBurst_SprintShooting", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_UIMetaData_Pistol_01_Burst_SprintShooting", "DA_UIMetaData_Pistol_01_Burst_SprintShooting", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_UIMetaData_Pistol_01_FullAuto", "DA_UIMetaData_Pistol_01_FullAuto", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_UIMetaData_Pistol_01_FullAuto_SprintShooting", "DA_UIMetaData_Pistol_01_FullAuto_SprintShooting", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_UIMetaData_Pistol_01_SprintShooting", "DA_UIMetaData_Pistol_01_SprintShooting", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/DA_UIMetaData_Pistol_01", "DA_UIMetaData_Pistol_01", UiMetaDataError, null),
        new(PistolStatsPackage, "UIFloatingPointStat_0", "/Game/Pioneer/Items/Firearms/Pistol_01/DA_UIMetaData_Pistol_01_Stats: UIFloatingPointStat.AttirbuteOverride at offset 2220: String length 1331734580 at offset 2276 is too large", null),
        new(PistolStatsPackage, "DA_UIMetaData_Pistol_01_Stats", UiMetaDataError, null),
        new(PistolStatsPackage, "UIProgressBarStat_0", "/Game/Pioneer/Items/Firearms/Pistol_01/DA_UIMetaData_Pistol_01_Stats: UIProgressBarStat.Modifiers at offset 2536: Count -1934671434 at offset 2595 is outside 0..1048576", null),
    ];
}
