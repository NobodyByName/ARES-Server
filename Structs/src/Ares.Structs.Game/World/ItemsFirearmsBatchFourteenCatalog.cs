using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a firearm asset extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 14.
/// </summary>
public sealed record FirearmBatchFourteenPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked quality redirector definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 14. Unresolved import references and
/// absent fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFourteenRedirectorDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    string? ActualItem,
    int? QualityLevel);

/// <summary>
/// Verified cooked item effect modifier entry in batch 14. Empty <c>Source</c> strings
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFourteenItemEffectDefinition(
    string TextFormatNamespace,
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue,
    int EffectType);

/// <summary>
/// Verified cooked <c>UIGameplayItemMetaDataItem_*</c> inner export summary extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 14. Undecoded outer <c>UIMetaDataAsset</c>
/// exports, unresolved <c>PersistenceDataAsset</c> references, and absent/empty fields remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFourteenUiMetaDataItemDefinition(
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
    ImmutableArray<FirearmBatchFourteenItemEffectDefinition> ItemEffectData);

/// <summary>
/// Verified cooked <c>UIStatsMetaDataItem_0</c> export from
/// <c>DA_UIMetaData_Pistol_HighPower_01_Stats</c> in batch 14. Unresolved references remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFourteenStatsMetaDataItemDefinition(
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset);

/// <summary>
/// Verified cooked dispersion state settings extracted from
/// <c>DA_DispersionState_Pistol_HighPower_01</c> in batch 14. Absent fields remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFourteenDispersionStateDefinition(
    string PackagePath,
    string AssetName,
    int SampleCount,
    double? FireDispersionMax,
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
/// <c>DA_ItemAnimationContainer_Pistol_HighPower_01</c> in batch 14. Unresolved import
/// references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFourteenAnimationContainerDefinition(
    string PackagePath,
    string AssetName,
    string? ArchetypeAnimations,
    string? WeaponAnimations,
    string? ArchetypeLocoStateAsset,
    double FiringAnimationAlpha,
    string AnimationTag,
    double TransFrequency,
    double TransDamping,
    double TransResponse,
    double WeightScale,
    double TranslationAlpha,
    double RotFrequency,
    double RotResponse);

/// <summary>
/// Verified cooked item skin slot definition extracted from
/// <c>DA_ItemSkinSlot_PistolHighPower01</c> in batch 14. Unresolved import references remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFourteenSkinSlotDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked recoil profile settings extracted from
/// <c>DA_RecoilProfile_Pistol_HighPower_01</c> in batch 14. Absent fields remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFourteenRecoilProfileDefinition(
    string PackagePath,
    string AssetName,
    int SampleCount,
    double RecoverySpeed,
    double? RecoveryDelay,
    double AdsGainMultiplier,
    double LerpSpeed,
    double ProceduralSwingSpeed,
    ImmutableArray<double>? YawProceduralRange,
    ImmutableArray<double> PitchProceduralRange);

/// <summary>
/// Verified cooked weapon animation metadata extracted from
/// <c>DA_WeaponAnimations_Pistol_HighPower_01</c> in batch 14. Unresolved object references
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFourteenWeaponAnimationDefinition(
    string PackagePath,
    string AssetName,
    string? GunDownPose,
    string? GunUpPose,
    string? BaseReloadAnimSequence,
    double BaseReloadBlendOutPoint,
    double ReloadActionTriggerTime,
    int ReloadActionCount,
    double FireEndBlendOutPoint,
    double AdsFireEndBlendOutPoint);

/// <summary>
/// Records an undecoded or errored export from <c>next-batch-items-firearms-14.json</c>
/// with its decoded payload explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchFourteenUndecodedExportDefinition(
    string PackagePath,
    string ExportName,
    string SchemaError,
    string? DecodedPayload);

/// <summary>
/// Verified firearm item definitions (batch 14) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 32 exports under <c>/Game/Pioneer/Items/Firearms/</c>
/// covering <c>Pistol_01_T2/T3</c>, <c>Pistol_HighPower_01</c>, and
/// <c>Pistol_Silenced_01/Ascended</c> (29 <c>complete</c> exports and 3 undecoded outer
/// <c>UIMetaDataAsset</c> exports explicitly left <see langword="null"/>).
/// </summary>
public static class ItemsFirearmsBatchFourteenCatalog
{
    private const string FirearmsNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms";
    private const string FirearmsDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms";
    private const string AscendedNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended";
    private const string AscendedDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended";
    private const string ModifiersNs = "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers";
    private const string MediumAmmoIcon = "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium";
    private const string LightAmmoIcon = "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light.T_UI_Ammo_Light";
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 9 extracted <c>DA_Persistence_*</c> definitions in batch 14.</summary>
    public static ImmutableArray<FirearmBatchFourteenPersistenceDefinition> PersistenceAssets { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Qualities/DA_Persistence_Pistol_01_T2", "DA_Persistence_Pistol_01_T2", "Online.Item.Weapon.Rifle.Pistol_01.2", 276503907),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Qualities/DA_Persistence_Pistol_01_T3", "DA_Persistence_Pistol_01_T3", "Online.Item.Weapon.Rifle.Pistol_01.3", 1407799927),
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/DA_Persistence_ItemSkinSlot_PistolHighPower01", "DA_Persistence_ItemSkinSlot_PistolHighPower01", "Online.Item.ItemSkinSlot.PistolHighPower01", 1946410718),
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/DA_Persistence_Pistol_HighPower_01", "DA_Persistence_Pistol_HighPower_01", "Online.Item.Weapon.Firearm.Pistol.HighPower_01", -2011391235),
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/Qualities/DA_Persistence_Pistol_HighPower_01_T0", "DA_Persistence_Pistol_HighPower_01_T0", "Online.Item.Weapon.Firearm.Pistol.HighPower_01.T0", 1858816158),
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/Qualities/DA_Persistence_Pistol_HighPower_01_T1", "DA_Persistence_Pistol_HighPower_01_T1", "Online.Item.Weapon.Firearm.Pistol.HighPower_01.T1", -853744599),
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/Qualities/DA_Persistence_Pistol_HighPower_01_T2", "DA_Persistence_Pistol_HighPower_01_T2", "Online.Item.Weapon.Firearm.Pistol.HighPower_01.T2", -119018899),
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/Qualities/DA_Persistence_Pistol_HighPower_01_T3", "DA_Persistence_Pistol_HighPower_01_T3", "Online.Item.Weapon.Firearm.Pistol.HighPower_01.T3", 168902929),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/DA_Persistence_Pistol_Silenced_01_Ascended", "DA_Persistence_Pistol_Silenced_01_Ascended", "Online.Item.Weapon.Firearm.Pistol.Silenced_01.Ascended", 1503033239),
    ];

    /// <summary>All 8 extracted <c>DA_Redirector_*</c> definitions in batch 14.</summary>
    public static ImmutableArray<FirearmBatchFourteenRedirectorDefinition> Redirectors { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Qualities/DA_Redirector_Pistol_01_T0", "DA_Redirector_Pistol_01_T0", null, null, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Qualities/DA_Redirector_Pistol_01_T1", "DA_Redirector_Pistol_01_T1", null, null, 1),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Qualities/DA_Redirector_Pistol_01_T2", "DA_Redirector_Pistol_01_T2", null, null, 2),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Qualities/DA_Redirector_Pistol_01_T3", "DA_Redirector_Pistol_01_T3", null, null, 3),
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/Qualities/DA_Redirector_Pistol_HighPower_01_T0", "DA_Redirector_Pistol_HighPower_01_T0", null, null, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/Qualities/DA_Redirector_Pistol_HighPower_01_T1", "DA_Redirector_Pistol_HighPower_01_T1", null, null, 1),
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/Qualities/DA_Redirector_Pistol_HighPower_01_T2", "DA_Redirector_Pistol_HighPower_01_T2", null, null, 2),
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/Qualities/DA_Redirector_Pistol_HighPower_01_T3", "DA_Redirector_Pistol_HighPower_01_T3", null, null, 3),
    ];

    /// <summary>All 6 extracted <c>UIGameplayItemMetaDataItem_*</c> inner exports in batch 14.</summary>
    public static ImmutableArray<FirearmBatchFourteenUiMetaDataItemDefinition> UiMetaDataItems { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/DA_UIMetaData_Pistol_HighPower_01", "UIGameplayItemMetaDataItem_0", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_PISTOL_HIGHPOWER_01", null, FirearmsDescNs, "ID_ITEMDESC_PISTOL_HIGHPOWER_01_SHORT", null, null, null, ["UI.ItemClassification.Category.Firearm.Pistol"], MediumAmmoIcon, "/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/T_UI_Icon_Pistol_HighPower_01_T3.T_UI_Icon_Pistol_HighPower_01_T3", "/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/T_UI_Icon_Pistol_HighPower_01_Big_A_T3.T_UI_Icon_Pistol_HighPower_01_Big_A_T3", null, []),
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/DA_UIMetaData_Pistol_HighPower_01", "UIGameplayItemMetaDataItem_1", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_PISTOL_HIGHPOWER_01", null, FirearmsDescNs, "ID_ITEMDESC_PISTOL_HIGHPOWER_01_SHORT", null, 3, 1, ["UI.ItemClassification.Category.Firearm.Pistol"], MediumAmmoIcon, "/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/T_UI_Icon_Pistol_HighPower_01_T0.T_UI_Icon_Pistol_HighPower_01_T0", "/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/T_UI_Icon_Pistol_HighPower_01_Big_A_T0.T_UI_Icon_Pistol_HighPower_01_Big_A_T0", "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", []),
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/DA_UIMetaData_Pistol_HighPower_01", "UIGameplayItemMetaDataItem_2", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_PISTOL_HIGHPOWER_01", null, FirearmsDescNs, "ID_ITEMDESC_PISTOL_HIGHPOWER_01_SHORT", null, 3, 2, ["UI.ItemClassification.Category.Firearm.Pistol"], MediumAmmoIcon, "/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/T_UI_Icon_Pistol_HighPower_01_T1.T_UI_Icon_Pistol_HighPower_01_T1", "/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/T_UI_Icon_Pistol_HighPower_01_Big_A_T1.T_UI_Icon_Pistol_HighPower_01_Big_A_T1", "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 13, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 16, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/DA_UIMetaData_Pistol_HighPower_01", "UIGameplayItemMetaDataItem_3", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_PISTOL_HIGHPOWER_01", null, FirearmsDescNs, "ID_ITEMDESC_PISTOL_HIGHPOWER_01_SHORT", null, 3, 3, ["UI.ItemClassification.Category.Firearm.Pistol"], MediumAmmoIcon, "/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/T_UI_Icon_Pistol_HighPower_01_T2.T_UI_Icon_Pistol_HighPower_01_T2", "/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/T_UI_Icon_Pistol_HighPower_01_Big_A_T2.T_UI_Icon_Pistol_HighPower_01_Big_A_T2", "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 26, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 33, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/DA_UIMetaData_Pistol_HighPower_01", "UIGameplayItemMetaDataItem_4", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_PISTOL_HIGHPOWER_01", null, FirearmsDescNs, "ID_ITEMDESC_PISTOL_HIGHPOWER_01_SHORT", null, 3, 4, ["UI.ItemClassification.Category.Firearm.Pistol"], MediumAmmoIcon, "/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/T_UI_Icon_Pistol_HighPower_01_T3.T_UI_Icon_Pistol_HighPower_01_T3", "/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/T_UI_Icon_Pistol_HighPower_01_Big_A_T3.T_UI_Icon_Pistol_HighPower_01_Big_A_T3", "ID_ITEMDISPLAYTAG_FIRINGMODE_SEMIAUTOMATIC", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 40, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 50, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/DA_UIMetaData_Pistol_Silenced_01_Ascended", "UIGameplayItemMetaDataItem_1", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_PISTOL_SILENCED_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_PISTOL_SILENCED_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/T_UI_Icon_Pistol_Silenced_01_Ascended_SmallIcon_T0.T_UI_Icon_Pistol_Silenced_01_Ascended_SmallIcon_T0", "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/T_UI_Icon_Pistol_Silenced_01_Ascended_BigIcon_T0.T_UI_Icon_Pistol_Silenced_01_Ascended_BigIcon_T0", "ID_ITEMDISPLAYTAG_FIRINGMODE_SLIDEACTION", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 30, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 40, 0)]),
    ];

    /// <summary>All 1 decoded <c>UIStatsMetaDataItem_*</c> exports in batch 14.</summary>
    public static ImmutableArray<FirearmBatchFourteenStatsMetaDataItemDefinition> StatsMetaDataItems { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/DA_UIMetaData_Pistol_HighPower_01_Stats", "UIStatsMetaDataItem_0", null),
    ];

    /// <summary>All 1 extracted <c>DA_DispersionState_*</c> definitions in batch 14.</summary>
    public static ImmutableArray<FirearmBatchFourteenDispersionStateDefinition> DispersionStates { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/DA_DispersionState_Pistol_HighPower_01", "DA_DispersionState_Pistol_HighPower_01", 10, null, 10, 0.1, 2, true, 0.5, 1.1, 0.65, 2, 1.5, 7, 0.2, 0.15),
    ];

    /// <summary>All 1 extracted <c>DA_ItemAnimationContainer_*</c> definitions in batch 14.</summary>
    public static ImmutableArray<FirearmBatchFourteenAnimationContainerDefinition> ItemAnimationContainers { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/DA_ItemAnimationContainer_Pistol_HighPower_01", "DA_ItemAnimationContainer_Pistol_HighPower_01", null, null, null, 1, "Animation.Item.Weapon.Firearm.Pistol", 3, 0.95, 0.6, 0.5, 0.5, 6, -1),
    ];

    /// <summary>All 1 extracted <c>DA_ItemSkinSlot_*</c> definitions in batch 14.</summary>
    public static ImmutableArray<FirearmBatchFourteenSkinSlotDefinition> SkinSlots { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/DA_ItemSkinSlot_PistolHighPower01", "DA_ItemSkinSlot_PistolHighPower01", null, ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.PistolHighPower01", "Online.Release.2.0"], 2),
    ];

    /// <summary>All 1 extracted <c>DA_RecoilProfile_*</c> definitions in batch 14.</summary>
    public static ImmutableArray<FirearmBatchFourteenRecoilProfileDefinition> RecoilProfiles { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/DA_RecoilProfile_Pistol_HighPower_01", "DA_RecoilProfile_Pistol_HighPower_01", 12, 1, null, 0.6, 0.35, 1, null, [0.20000000298023224, 0.5]),
    ];

    /// <summary>All 1 extracted <c>DA_WeaponAnimations_*</c> definitions in batch 14.</summary>
    public static ImmutableArray<FirearmBatchFourteenWeaponAnimationDefinition> WeaponAnimations { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/DA_WeaponAnimations_Pistol_HighPower_01", "DA_WeaponAnimations_Pistol_HighPower_01", null, null, null, 2.5, 2.33, 10, 1.5, 1.5),
    ];

    /// <summary>All 3 undecoded/errored exports recorded explicitly as <see langword="null"/>.</summary>
    public static ImmutableArray<FirearmBatchFourteenUndecodedExportDefinition> UndecodedExports { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/DA_UIMetaData_Pistol_HighPower_01", "DA_UIMetaData_Pistol_HighPower_01", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/DA_UIMetaData_Pistol_HighPower_01_Stats", "DA_UIMetaData_Pistol_HighPower_01_Stats", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Ascended/DA_UIMetaData_Pistol_Silenced_01_Ascended", "DA_UIMetaData_Pistol_Silenced_01_Ascended", UiMetaDataError, null),
    ];
}
