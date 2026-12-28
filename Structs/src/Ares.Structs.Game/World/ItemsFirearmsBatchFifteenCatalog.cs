using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a firearm asset extracted from
/// <c>/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/</c> in batch 15.
/// </summary>
public sealed record FirearmBatchFifteenPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked quality redirector definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Qualities/</c> in batch 15. Unresolved
/// import references and absent fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFifteenRedirectorDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    string? ActualItem,
    int? QualityLevel);

/// <summary>
/// Verified cooked item effect modifier entry in batch 15. Empty <c>Source</c> strings
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFifteenItemEffectDefinition(
    string TextFormatNamespace,
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue,
    int EffectType);

/// <summary>
/// Verified cooked <c>UIGameplayItemMetaDataItem_*</c> inner export summary extracted from
/// <c>/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/</c> in batch 15. Undecoded outer
/// <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> references, and
/// absent/empty fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFifteenUiMetaDataItemDefinition(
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
    ImmutableArray<FirearmBatchFifteenItemEffectDefinition> ItemEffectData);

/// <summary>
/// Verified cooked <c>DA_Upgrade_*</c> definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Upgrades/</c> in batch 15.
/// Unresolved import references and absent/empty fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFifteenUpgradeDefinition(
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
    ImmutableArray<FirearmBatchFifteenItemEffectDefinition> ItemEffectData);

/// <summary>
/// Verified cooked <c>UIStatsMetaDataItem_0</c> export from
/// <c>DA_UIMetaData_Pistol_Silenced_01_Stats</c> in batch 15. Unresolved references remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFifteenStatsMetaDataItemDefinition(
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset);

/// <summary>
/// Verified cooked dispersion state settings extracted from
/// <c>DA_DispersionState_Pistol_Silenced_01</c> in batch 15.
/// </summary>
public sealed record FirearmBatchFifteenDispersionStateDefinition(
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
/// Verified cooked item animation container settings extracted from
/// <c>DA_ItemAnimationContainer_Pistol_Silenced_01_SemiAuto</c> in batch 15. Unresolved
/// import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFifteenAnimationContainerDefinition(
    string PackagePath,
    string AssetName,
    string? ArchetypeAnimations,
    string? WeaponAnimations,
    string? ArchetypeLocoStateAsset,
    double FiringAnimationAlpha,
    double FiringActionDelay,
    string AnimationTag,
    double TransFrequency,
    double TransDamping,
    double TransResponse,
    double TranslationAlpha,
    double RotFrequency,
    double RotDamping,
    double RotResponse,
    double RotationAlpha);

/// <summary>
/// Verified cooked recoil profile settings extracted from
/// <c>DA_RecoilProfile_Pistol_Silenced_01</c> in batch 15. Absent fields remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFifteenRecoilProfileDefinition(
    string PackagePath,
    string AssetName,
    int SampleCount,
    double RecoverySpeed,
    double? RecoveryDelay,
    double? AdsGainMultiplier,
    double LerpSpeed,
    double? ProceduralSwingSpeed,
    ImmutableArray<double>? YawProceduralRange,
    ImmutableArray<double> PitchProceduralRange);

/// <summary>
/// Records an undecoded or errored export from <c>next-batch-items-firearms-15.json</c>
/// with its decoded payload explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFifteenUndecodedExportDefinition(
    string PackagePath,
    string ExportName,
    string SchemaError,
    string? DecodedPayload);

/// <summary>
/// Verified firearm item definitions (batch 15) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 35 exports under
/// <c>/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/</c> (29 <c>complete</c> exports and
/// 6 undecoded outer <c>UIMetaDataAsset</c> exports explicitly left <see langword="null"/>).
/// </summary>
public static class ItemsFirearmsBatchFifteenCatalog
{
    private const string FirearmsNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms";
    private const string FirearmsDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms";
    private const string AscendedNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended";
    private const string AscendedDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended";
    private const string AscendedUpgradeNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_AscendedUpgrades.ST_ItemNames_AscendedUpgrades";
    private const string AscendedUpgradeDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_AscendedUpgrades.ST_ItemDescriptions_AscendedUpgrades";
    private const string InventoryNs = "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory";
    private const string ModifiersNs = "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers";
    private const string LightAmmoIcon = "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light.T_UI_Ammo_Light";
    private const string AscendedIcon = "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/T_UI_Icon_Pistol_Silenced_01_Ascended_SmallIcon_T0.T_UI_Icon_Pistol_Silenced_01_Ascended_SmallIcon_T0";
    private const string AscendedBigIcon = "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/T_UI_Icon_Pistol_Silenced_01_Ascended_BigIcon_T0.T_UI_Icon_Pistol_Silenced_01_Ascended_BigIcon_T0";
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 8 extracted <c>DA_Persistence_*</c> definitions in batch 15.</summary>
    public static ImmutableArray<FirearmBatchFifteenPersistenceDefinition> PersistenceAssets { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/DA_Persistence_Pistol_Silenced_01_IncendiaryRounds", "DA_Persistence_Pistol_Silenced_01_IncendiaryRounds", "Online.Item.Weapon.Firearm.Pistol.Silenced_01.Ascended.IncendiaryRounds", 1826903696),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/DA_Persistence_Pistol_Silenced_01_SemiAuto", "DA_Persistence_Pistol_Silenced_01_SemiAuto", "Online.Item.Weapon.Firearm.Pistol.Silenced_01.Ascended.SemiAuto", 1677346789),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/DA_Persistence_Pistol_Silenced_01_SemiAuto_SprintShooting", "DA_Persistence_Pistol_Silenced_01_SemiAuto_SprintShooting", "Online.Item.Weapon.Firearm.Pistol.Silenced_01.Ascended.SemiAuto_SprintShooting", -330931193),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/DA_Persistence_Pistol_Silenced_01", "DA_Persistence_Pistol_Silenced_01", "Online.Item.Weapon.Firearm.Pistol.Silenced_01", 151930098),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Qualities/DA_Persistence_Pistol_Silenced_01_T0", "DA_Persistence_Pistol_Silenced_01_T0", "Online.Item.Weapon.Firearm.Pistol.Silenced_01.T0", -1119818372),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Qualities/DA_Persistence_Pistol_Silenced_01_T1", "DA_Persistence_Pistol_Silenced_01_T1", "Online.Item.Weapon.Firearm.Pistol.Silenced_01.T1", 1992585880),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Qualities/DA_Persistence_Pistol_Silenced_01_T2", "DA_Persistence_Pistol_Silenced_01_T2", "Online.Item.Weapon.Firearm.Pistol.Silenced_01.T2", 1370600620),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Qualities/DA_Persistence_Pistol_Silenced_01_T3", "DA_Persistence_Pistol_Silenced_01_T3", "Online.Item.Weapon.Firearm.Pistol.Silenced_01.T3", 1920326798),
    ];

    /// <summary>All 3 extracted <c>DA_Redirector_*</c> definitions in batch 15.</summary>
    public static ImmutableArray<FirearmBatchFifteenRedirectorDefinition> Redirectors { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Qualities/DA_Redirector_Pistol_Silenced_01_T0", "DA_Redirector_Pistol_Silenced_01_T0", null, null, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Qualities/DA_Redirector_Pistol_Silenced_01_T1", "DA_Redirector_Pistol_Silenced_01_T1", null, null, 1),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Qualities/DA_Redirector_Pistol_Silenced_01_T2", "DA_Redirector_Pistol_Silenced_01_T2", null, null, 2),
    ];

    /// <summary>All 9 extracted <c>UIGameplayItemMetaDataItem_*</c> inner exports in batch 15.</summary>
    public static ImmutableArray<FirearmBatchFifteenUiMetaDataItemDefinition> UiMetaDataItems { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/DA_UIMetaData_Pistol_Silenced_01_IncendiaryRounds", "UIGameplayItemMetaDataItem_1", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_PISTOL_SILENCED_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_PISTOL_SILENCED_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, AscendedIcon, AscendedBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_SLIDEACTION", [new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 30, 0), new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 40, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/DA_UIMetaData_Pistol_Silenced_01_SemiAuto", "UIGameplayItemMetaDataItem_1", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_PISTOL_SILENCED_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_PISTOL_SILENCED_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, AscendedIcon, AscendedBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", [new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 30, 0), new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 40, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/DA_UIMetaData_Pistol_Silenced_01_SemiAuto_SprintShooting", "UIGameplayItemMetaDataItem_1", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_PISTOL_SILENCED_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_PISTOL_SILENCED_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, AscendedIcon, AscendedBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", [new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 30, 0), new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 40, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/DA_UIMetaData_Pistol_Silenced_01_TrackerRounds", "UIGameplayItemMetaDataItem_1", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_PISTOL_SILENCED_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_PISTOL_SILENCED_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, AscendedIcon, AscendedBigIcon, "ID_ITEMDISPLAYTAG_FIRINGMODE_SLIDEACTION", [new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 30, 0), new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 40, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/DA_UIMetaData_Pistol_Silenced_01", "UIGameplayItemMetaDataItem_1", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_PISTOL_SILENCED_01", null, FirearmsDescNs, "ID_ITEMDESC_PISTOL_SILENCED_01_SHORT", null, null, null, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/T_UI_Icon_Pistol_Silenced_01_SmallIcon_T3.T_UI_Icon_Pistol_Silenced_01_SmallIcon_T3", "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/T_UI_Icon_Pistol_Silenced_01_BigIcon_T3.T_UI_Icon_Pistol_Silenced_01_BigIcon_T3", null, []),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/DA_UIMetaData_Pistol_Silenced_01", "UIGameplayItemMetaDataItem_56", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_PISTOL_SILENCED_01", null, FirearmsDescNs, "ID_ITEMDESC_PISTOL_SILENCED_01_SHORT", null, 1, 1, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/T_UI_Icon_Pistol_Silenced_01_SmallIcon_T0.T_UI_Icon_Pistol_Silenced_01_SmallIcon_T0", "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/T_UI_Icon_Pistol_Silenced_01_BigIcon_T0.T_UI_Icon_Pistol_Silenced_01_BigIcon_T0", "ID_ITEMDISPLAYTAG_FIRINGMODE_SLIDEACTION", []),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/DA_UIMetaData_Pistol_Silenced_01", "UIGameplayItemMetaDataItem_63", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_PISTOL_SILENCED_01", null, FirearmsDescNs, "ID_ITEMDESC_PISTOL_SILENCED_01_SHORT", null, 1, 2, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/T_UI_Icon_Pistol_Silenced_01_SmallIcon_T1.T_UI_Icon_Pistol_Silenced_01_SmallIcon_T1", "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/T_UI_Icon_Pistol_Silenced_01_BigIcon_T1.T_UI_Icon_Pistol_Silenced_01_BigIcon_T1", "ID_ITEMDISPLAYTAG_FIRINGMODE_SLIDEACTION", [new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 10, 0), new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 13, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/DA_UIMetaData_Pistol_Silenced_01", "UIGameplayItemMetaDataItem_70", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_PISTOL_SILENCED_01", null, FirearmsDescNs, "ID_ITEMDESC_PISTOL_SILENCED_01_SHORT", null, 1, 3, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/T_UI_Icon_Pistol_Silenced_01_SmallIcon_T2.T_UI_Icon_Pistol_Silenced_01_SmallIcon_T2", "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/T_UI_Icon_Pistol_Silenced_01_BigIcon_T2.T_UI_Icon_Pistol_Silenced_01_BigIcon_T2", "ID_ITEMDISPLAYTAG_FIRINGMODE_SLIDEACTION", [new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 20, 0), new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 26, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/DA_UIMetaData_Pistol_Silenced_01", "UIGameplayItemMetaDataItem_77", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_PISTOL_SILENCED_01", null, FirearmsDescNs, "ID_ITEMDESC_PISTOL_SILENCED_01_SHORT", null, 1, 4, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/T_UI_Icon_Pistol_Silenced_01_SmallIcon_T3.T_UI_Icon_Pistol_Silenced_01_SmallIcon_T3", "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/T_UI_Icon_Pistol_Silenced_01_BigIcon_T3.T_UI_Icon_Pistol_Silenced_01_BigIcon_T3", "ID_ITEMDISPLAYTAG_FIRINGMODE_SLIDEACTION", [new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 30, 0), new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 40, 0)]),
    ];

    /// <summary>All 5 extracted <c>DA_Upgrade_*</c> definitions in batch 15.</summary>
    public static ImmutableArray<FirearmBatchFifteenUpgradeDefinition> Upgrades { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Upgrades/DA_Upgrade_Pistol_Silenced_01_Ascended", "DA_Upgrade_Pistol_Silenced_01_Ascended", InventoryNs, "ID_INVENTORY_ITEM_TOOLTIP_AMPLIFIED_DURABILITY_TITLE", null, InventoryNs, "ID_INVENTORY_AMPLIFIED_DURABILITY_INFO", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_Amplified.T_UI_Icon_Upgrade_Amplified", true, null, ["/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Upgrades/DA_Upgrade_Pistol_Silenced_01_IncendiaryRounds.DA_Upgrade_Pistol_Silenced_01_IncendiaryRounds", "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Upgrades/DA_Upgrade_Pistol_Silenced_01_SemiAuto.DA_Upgrade_Pistol_Silenced_01_SemiAuto", "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Upgrades/DA_Upgrade_Pistol_Silenced_01_TrackerRounds.DA_Upgrade_Pistol_Silenced_01_TrackerRounds"], []),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Upgrades/DA_Upgrade_Pistol_Silenced_01_IncendiaryRounds", "DA_Upgrade_Pistol_Silenced_01_IncendiaryRounds", AscendedUpgradeNameNs, "ST_ITEMNAME_ACSENDEDUPGRADE_INCENDIARYROUNDS", null, AscendedUpgradeDescNs, "ST_ITEMDESC_ACSENDEDUPGRADE_INCENDIARYROUNDS", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_IncendiaryAmmo.T_UI_Icon_Upgrade_IncendiaryAmmo", null, null, [], [new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_BURNDAMAGEOVERTIME_POSITIVE", null, 5, 0), new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_BURNDURATION_POSITIVE", null, 2, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Upgrades/DA_Upgrade_Pistol_Silenced_01_SemiAuto", "DA_Upgrade_Pistol_Silenced_01_SemiAuto", AscendedUpgradeNameNs, "ST_ITEMNAME_ACSENDEDUPGRADE_SEMIAUTO", null, AscendedUpgradeDescNs, "ST_ITEMDESC_ACSENDEDUPGRADE_SEMIAUTO", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_SemiAuto.T_UI_Icon_Upgrade_SemiAuto", null, null, ["/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Upgrades/DA_Upgrade_Pistol_Silenced_01_SprintShooting.DA_Upgrade_Pistol_Silenced_01_SprintShooting"], [new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 150, 0), new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_HEADSHOTMULTIPLIER_NEGATIVE", null, 20, 1), new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIREDISPERSIONGAIN_NEGATIVE", null, 40, 1)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Upgrades/DA_Upgrade_Pistol_Silenced_01_SprintShooting", "DA_Upgrade_Pistol_Silenced_01_SprintShooting", AscendedUpgradeNameNs, "ST_ITEMNAME_ACSENDEDUPGRADE_SPRINTSHOOTING", null, AscendedUpgradeDescNs, "ST_ITEMDESC_ACSENDEDUPGRADE_SPRINTSHOOTING", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_SprintShooting.T_UI_Icon_Upgrade_SprintShooting", null, null, [], []),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Upgrades/DA_Upgrade_Pistol_Silenced_01_TrackerRounds", "DA_Upgrade_Pistol_Silenced_01_TrackerRounds", AscendedUpgradeNameNs, "ST_ITEMNAME_ACSENDEDUPGRADE_TRACKERROUNDS", null, AscendedUpgradeDescNs, "ST_ITEMDESC_ACSENDEDUPGRADE_TRACKERROUNDS", null, "/Game/Pioneer/UI/Assets/Icons/Ascended_upgrades/T_UI_Icon_Upgrade_TrackerRonds.T_UI_Icon_Upgrade_TrackerRonds", null, null, [], [new FirearmBatchFifteenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_TRACKERDURATION_POSITIVE", null, 5, 0)]),
    ];

    /// <summary>All 1 decoded <c>UIStatsMetaDataItem_*</c> exports in batch 15.</summary>
    public static ImmutableArray<FirearmBatchFifteenStatsMetaDataItemDefinition> StatsMetaDataItems { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/DA_UIMetaData_Pistol_Silenced_01_Stats", "UIStatsMetaDataItem_0", null),
    ];

    /// <summary>All 1 extracted <c>DA_DispersionState_*</c> definitions in batch 15.</summary>
    public static ImmutableArray<FirearmBatchFifteenDispersionStateDefinition> DispersionStates { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/DA_DispersionState_Pistol_Silenced_01", "DA_DispersionState_Pistol_Silenced_01", 12, 2, 10, 0.2, 2.2, true, 0.5, 0.8, 0.65, 2, 1.5, 7, 0.35, 0.15),
    ];

    /// <summary>All 1 extracted <c>DA_ItemAnimationContainer_*</c> definitions in batch 15.</summary>
    public static ImmutableArray<FirearmBatchFifteenAnimationContainerDefinition> ItemAnimationContainers { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/DA_ItemAnimationContainer_Pistol_Silenced_01_SemiAuto", "DA_ItemAnimationContainer_Pistol_Silenced_01_SemiAuto", null, null, null, 1, 0.1, "Animation.Item.Weapon.Firearm.Pistol.Silenced", 4, 0.95, 0.6, 0.5, 2.5, 0.6, 0.5, 0.7),
    ];

    /// <summary>All 1 extracted <c>DA_RecoilProfile_*</c> definitions in batch 15.</summary>
    public static ImmutableArray<FirearmBatchFifteenRecoilProfileDefinition> RecoilProfiles { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/DA_RecoilProfile_Pistol_Silenced_01", "DA_RecoilProfile_Pistol_Silenced_01", 12, 0.35, null, null, 0.3, null, null, [0.20000000298023224, 0.5]),
    ];

    /// <summary>All 6 undecoded/errored exports recorded explicitly as <see langword="null"/>.</summary>
    public static ImmutableArray<FirearmBatchFifteenUndecodedExportDefinition> UndecodedExports { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/DA_UIMetaData_Pistol_Silenced_01_IncendiaryRounds", "DA_UIMetaData_Pistol_Silenced_01_IncendiaryRounds", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/DA_UIMetaData_Pistol_Silenced_01_SemiAuto", "DA_UIMetaData_Pistol_Silenced_01_SemiAuto", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/DA_UIMetaData_Pistol_Silenced_01_SemiAuto_SprintShooting", "DA_UIMetaData_Pistol_Silenced_01_SemiAuto_SprintShooting", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/Permutations/DA_UIMetaData_Pistol_Silenced_01_TrackerRounds", "DA_UIMetaData_Pistol_Silenced_01_TrackerRounds", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/DA_UIMetaData_Pistol_Silenced_01", "DA_UIMetaData_Pistol_Silenced_01", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/DA_UIMetaData_Pistol_Silenced_01_Stats", "DA_UIMetaData_Pistol_Silenced_01_Stats", UiMetaDataError, null),
    ];
}
