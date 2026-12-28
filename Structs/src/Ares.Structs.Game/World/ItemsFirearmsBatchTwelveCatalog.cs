using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a firearm asset extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 12.
/// </summary>
public sealed record FirearmBatchTwelvePersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked quality redirector definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/LMG_Medium_01/Qualities/</c> in batch 12. Unresolved
/// import references and absent fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchTwelveRedirectorDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    string? ActualItem,
    int? QualityLevel);

/// <summary>
/// Verified cooked item effect modifier entry in batch 12. Empty <c>Source</c> strings
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchTwelveItemEffectDefinition(
    string TextFormatNamespace,
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue,
    int EffectType);

/// <summary>
/// Verified cooked <c>UIGameplayItemMetaDataItem_*</c> inner export summary extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 12. Undecoded outer <c>UIMetaDataAsset</c>
/// exports, unresolved <c>PersistenceDataAsset</c> references, and absent/empty fields remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchTwelveUiMetaDataItemDefinition(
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
    ImmutableArray<FirearmBatchTwelveItemEffectDefinition> ItemEffectData);

/// <summary>
/// Verified cooked <c>UIStatsMetaDataItem_0</c> entry from
/// <c>DA_UIMetaData_LMG_Medium_01_Stats</c> in batch 12. Unresolved references remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchTwelveStatsMetaDataItemDefinition(
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset);

/// <summary>
/// Verified cooked dispersion state settings extracted from
/// <c>DA_DispersionState_LMG_Medium_01</c> in batch 12.
/// </summary>
public sealed record FirearmBatchTwelveDispersionStateDefinition(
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
/// <c>DA_ItemSkinSlot_LMGMedium01</c> in batch 12. Unresolved import references remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchTwelveSkinSlotDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked recoil profile settings extracted from
/// <c>DA_RecoilProfile_LMG_Medium_01</c> in batch 12. Absent fields remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchTwelveRecoilProfileDefinition(
    string PackagePath,
    string AssetName,
    int SampleCount,
    double? RecoverySpeed,
    double? RecoveryDelay,
    double? AdsGainMultiplier,
    double LerpSpeed,
    double ProceduralSwingSpeed,
    ImmutableArray<double> YawProceduralRange,
    ImmutableArray<double> PitchProceduralRange);

/// <summary>
/// Verified cooked visual weapon mod part definition extracted from
/// <c>DA_Visual_WeaponMod_Mag_LMG_Medium_01</c> in batch 12. Unresolved mesh references
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchTwelveVisualPartDefinition(
    string PackagePath,
    string AssetName,
    bool VisualPart,
    string? Mesh,
    bool CanBeSpawnedDynamically,
    string AttachmentSocket);

/// <summary>
/// Verified cooked visual animation container reference extracted from
/// <c>DA_Visuals_Pistol_01_AutoFire</c> in batch 12. Unresolved import references remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchTwelveVisualAnimationRefDefinition(
    string PackagePath,
    string AssetName,
    string? WeaponAnimations);

/// <summary>
/// Verified cooked weapon animation mod metadata extracted from
/// <c>DA_WeaponAnimations_Mod_Pistol_01_AutoFire</c> in batch 12. Unresolved object
/// references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchTwelveWeaponAnimationDefinition(
    string PackagePath,
    string AssetName,
    int FireCount,
    bool UseCustomAdsFire,
    int AdsFireCount,
    string? FireEndAnimSequence,
    double FireEndBlendOutPoint,
    string? AdsFireEndAnimSequence,
    double AdsFireEndBlendOutPoint);

/// <summary>
/// Records an undecoded or errored export from <c>next-batch-items-firearms-12.json</c>
/// with its decoded payload explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchTwelveUndecodedExportDefinition(
    string PackagePath,
    string ExportName,
    string SchemaError,
    string? DecodedPayload);

/// <summary>
/// Verified firearm item definitions (batch 12) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 32 exports under <c>/Game/Pioneer/Items/Firearms/</c>
/// covering <c>LMG_Medium_01</c> and <c>Pistol_01/Ascended</c> (28 <c>complete</c> exports
/// and 4 errored/undecoded exports explicitly left <see langword="null"/>).
/// </summary>
public static class ItemsFirearmsBatchTwelveCatalog
{
    private const string FirearmsNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms";
    private const string FirearmsDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms";
    private const string AscendedNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended";
    private const string AscendedDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended";
    private const string ModifiersNs = "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers";
    private const string MediumAmmoIcon = "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium";
    private const string LightAmmoIcon = "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light.T_UI_Ammo_Light";
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 11 extracted <c>DA_Persistence_*</c> definitions in batch 12.</summary>
    public static ImmutableArray<FirearmBatchTwelvePersistenceDefinition> PersistenceAssets { get; } = [
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/DA_Persistence_ItemSkinSlot_LMGMedium01", "DA_Persistence_ItemSkinSlot_LMGMedium01", "Online.Item.ItemSkinSlot.LMGMedium01", -1695051538),
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/DA_Persistence_LMG_Medium_01", "DA_Persistence_LMG_Medium_01", "Online.Item.Weapon.Firearm.LMG.Medium_01", -1448953711),
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/Qualities/DA_Persistence_LMG_Medium_01_T0", "DA_Persistence_LMG_Medium_01_T0", "Online.Item.Weapon.Firearm.LMG.Medium_01.T0", 1316261334),
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/Qualities/DA_Persistence_LMG_Medium_01_T1", "DA_Persistence_LMG_Medium_01_T1", "Online.Item.Weapon.Firearm.LMG.Medium_01.T1", -595016198),
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/Qualities/DA_Persistence_LMG_Medium_01_T2", "DA_Persistence_LMG_Medium_01_T2", "Online.Item.Weapon.Firearm.LMG.Medium_01.T2", 2125834231),
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/Qualities/DA_Persistence_LMG_Medium_01_T3", "DA_Persistence_LMG_Medium_01_T3", "Online.Item.Weapon.Firearm.LMG.Medium_01.T3", 747891994),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/DA_Persistence_Pistol_01_Ascended", "DA_Persistence_Pistol_01_Ascended", "Online.Item.Weapon.Rifle.Pistol_01.Ascended", -1040556465),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_Persistence_Pistol_01_Burst", "DA_Persistence_Pistol_01_Burst", "Online.Item.Weapon.Rifle.Pistol_01.Ascended.Burst", -2055223675),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_Persistence_Pistol_01_Burst_IncreasedBurst", "DA_Persistence_Pistol_01_Burst_IncreasedBurst", "Online.Item.Weapon.Rifle.Pistol_01.Ascended.Burst_IncreasedBurst", -271134673),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_Persistence_Pistol_01_Burst_IncreasedBurst_SprintShooting", "DA_Persistence_Pistol_01_Burst_IncreasedBurst_SprintShooting", "Online.Item.Weapon.Rifle.Pistol_01.Ascended.Burst_IncreasedBurst_SprintShooting", 505647652),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Permutations/DA_Persistence_Pistol_01_Burst_SprintShooting", "DA_Persistence_Pistol_01_Burst_SprintShooting", "Online.Item.Weapon.Rifle.Pistol_01.Ascended.Burst_SprintShooting", -1940041036),
    ];

    /// <summary>All 4 extracted <c>DA_Redirector_*</c> definitions in batch 12.</summary>
    public static ImmutableArray<FirearmBatchTwelveRedirectorDefinition> Redirectors { get; } = [
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/Qualities/DA_Redirector_LMG_Medium_01_T0", "DA_Redirector_LMG_Medium_01_T0", null, null, null),
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/Qualities/DA_Redirector_LMG_Medium_01_T1", "DA_Redirector_LMG_Medium_01_T1", null, null, 1),
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/Qualities/DA_Redirector_LMG_Medium_01_T2", "DA_Redirector_LMG_Medium_01_T2", null, null, 2),
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/Qualities/DA_Redirector_LMG_Medium_01_T3", "DA_Redirector_LMG_Medium_01_T3", null, null, 3),
    ];

    /// <summary>All 6 extracted <c>UIGameplayItemMetaDataItem_*</c> inner exports in batch 12.</summary>
    public static ImmutableArray<FirearmBatchTwelveUiMetaDataItemDefinition> UiMetaDataItems { get; } = [
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/DA_UIMetaData_LMG_Medium_01", "UIGameplayItemMetaDataItem_0", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_LMG_MEDIUM_01", null, FirearmsDescNs, "ID_ITEMDESC_LMG_MEDIUM_01_SHORT", null, null, null, ["UI.ItemClassification.Category.Firearm.LMG"], MediumAmmoIcon, "/Game/Pioneer/Items/Firearms/LMG_Medium_01/T_UI_Icon_LMG_Medium_01_T3.T_UI_Icon_LMG_Medium_01_T3", "/Game/Pioneer/Items/Firearms/LMG_Medium_01/T_UI_Icon_LMG_Medium_01_Big_A_T3.T_UI_Icon_LMG_Medium_01_Big_A_T3", []),
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/DA_UIMetaData_LMG_Medium_01", "UIGameplayItemMetaDataItem_1", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_LMG_MEDIUM_01", null, FirearmsDescNs, "ID_ITEMDESC_LMG_MEDIUM_01_SHORT", null, 3, 1, ["UI.ItemClassification.Category.Firearm.LMG"], MediumAmmoIcon, "/Game/Pioneer/Items/Firearms/LMG_Medium_01/T_UI_Icon_LMG_Medium_01_T0.T_UI_Icon_LMG_Medium_01_T0", "/Game/Pioneer/Items/Firearms/LMG_Medium_01/T_UI_Icon_LMG_Medium_01_Big_A_T0.T_UI_Icon_LMG_Medium_01_Big_A_T0", []),
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/DA_UIMetaData_LMG_Medium_01", "UIGameplayItemMetaDataItem_2", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_LMG_MEDIUM_01", null, FirearmsDescNs, "ID_ITEMDESC_LMG_MEDIUM_01_SHORT", null, 3, 2, ["UI.ItemClassification.Category.Firearm.LMG"], MediumAmmoIcon, "/Game/Pioneer/Items/Firearms/LMG_Medium_01/T_UI_Icon_LMG_Medium_01_T1.T_UI_Icon_LMG_Medium_01_T1", "/Game/Pioneer/Items/Firearms/LMG_Medium_01/T_UI_Icon_LMG_Medium_01_Big_A_T1.T_UI_Icon_LMG_Medium_01_Big_A_T1", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 15, 0)]),
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/DA_UIMetaData_LMG_Medium_01", "UIGameplayItemMetaDataItem_3", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_LMG_MEDIUM_01", null, FirearmsDescNs, "ID_ITEMDESC_LMG_MEDIUM_01_SHORT", null, 3, 3, ["UI.ItemClassification.Category.Firearm.LMG"], MediumAmmoIcon, "/Game/Pioneer/Items/Firearms/LMG_Medium_01/T_UI_Icon_LMG_Medium_01_T2.T_UI_Icon_LMG_Medium_01_T2", "/Game/Pioneer/Items/Firearms/LMG_Medium_01/T_UI_Icon_LMG_Medium_01_Big_A_T2.T_UI_Icon_LMG_Medium_01_Big_A_T2", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 30, 0)]),
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/DA_UIMetaData_LMG_Medium_01", "UIGameplayItemMetaDataItem_4", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_LMG_MEDIUM_01", null, FirearmsDescNs, "ID_ITEMDESC_LMG_MEDIUM_01_SHORT", null, 3, 4, ["UI.ItemClassification.Category.Firearm.LMG"], MediumAmmoIcon, "/Game/Pioneer/Items/Firearms/LMG_Medium_01/T_UI_Icon_LMG_Medium_01_T3.T_UI_Icon_LMG_Medium_01_T3", "/Game/Pioneer/Items/Firearms/LMG_Medium_01/T_UI_Icon_LMG_Medium_01_Big_A_T3.T_UI_Icon_LMG_Medium_01_Big_A_T3", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 45, 0)]),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/DA_UIMetaData_Pistol_01_Ascended", "UIGameplayItemMetaDataItem_0", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_PISTOL_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_PISTOL_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.Pistol"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/T_UI_Icon_Pistol_01_Ascended_T0.T_UI_Icon_Pistol_01_Ascended_T0", "/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/T_UI_Icon_Pistol_01_Ascended_BigIcon_T0.T_UI_Icon_Pistol_01_Ascended_BigIcon_T0", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 50, 0)]),
    ];

    /// <summary>All 1 decoded <c>UIStatsMetaDataItem_*</c> exports in batch 12.</summary>
    public static ImmutableArray<FirearmBatchTwelveStatsMetaDataItemDefinition> StatsMetaDataItems { get; } = [
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/DA_UIMetaData_LMG_Medium_01_Stats", "UIStatsMetaDataItem_0", null),
    ];

    /// <summary>All 1 extracted <c>DA_DispersionState_*</c> definitions in batch 12.</summary>
    public static ImmutableArray<FirearmBatchTwelveDispersionStateDefinition> DispersionStates { get; } = [
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/DA_DispersionState_LMG_Medium_01", "DA_DispersionState_LMG_Medium_01", 80, 1, 8, 0.5, 4, true, 0.8, 2, 0.95, 0, 0, 10, 0.2, 0.05),
    ];

    /// <summary>All 1 extracted <c>DA_ItemSkinSlot_*</c> definitions in batch 12.</summary>
    public static ImmutableArray<FirearmBatchTwelveSkinSlotDefinition> SkinSlots { get; } = [
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/DA_ItemSkinSlot_LMGMedium01", "DA_ItemSkinSlot_LMGMedium01", null, ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.LMGMedium01", "Online.Release.2.0"], 2),
    ];

    /// <summary>All 1 extracted <c>DA_RecoilProfile_*</c> definitions in batch 12.</summary>
    public static ImmutableArray<FirearmBatchTwelveRecoilProfileDefinition> RecoilProfiles { get; } = [
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/DA_RecoilProfile_LMG_Medium_01", "DA_RecoilProfile_LMG_Medium_01", 1, null, null, null, 0.2, 0.2, [-0.3, 0.3], [0.2, 0.2]),
    ];

    /// <summary>All 1 extracted <c>DA_Visual_WeaponMod_*</c> definitions in batch 12.</summary>
    public static ImmutableArray<FirearmBatchTwelveVisualPartDefinition> VisualParts { get; } = [
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/DA_Visual_WeaponMod_Mag_LMG_Medium_01", "DA_Visual_WeaponMod_Mag_LMG_Medium_01", true, null, true, "weapon_mag"),
    ];

    /// <summary>All 1 extracted <c>DA_Visuals_*</c> animation references in batch 12.</summary>
    public static ImmutableArray<FirearmBatchTwelveVisualAnimationRefDefinition> VisualAnimationRefs { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Animations/DA_Visuals_Pistol_01_AutoFire", "DA_Visuals_Pistol_01_AutoFire", null),
    ];

    /// <summary>All 1 extracted <c>DA_WeaponAnimations_Mod_*</c> definitions in batch 12.</summary>
    public static ImmutableArray<FirearmBatchTwelveWeaponAnimationDefinition> WeaponAnimations { get; } = [
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/Animations/DA_WeaponAnimations_Mod_Pistol_01_AutoFire", "DA_WeaponAnimations_Mod_Pistol_01_AutoFire", 1, true, 1, null, 0, null, 0),
    ];

    /// <summary>All 4 undecoded/errored exports recorded explicitly as <see langword="null"/>.</summary>
    public static ImmutableArray<FirearmBatchTwelveUndecodedExportDefinition> UndecodedExports { get; } = [
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/DA_ItemAnimationContainer_LMG_Medium_01", "DA_ItemAnimationContainer_LMG_Medium_01", "/Game/Pioneer/Items/Firearms/LMG_Medium_01/DA_ItemAnimationContainer_LMG_Medium_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 1771: Struct BWABlendSettings has no known layout", null),
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/DA_UIMetaData_LMG_Medium_01", "DA_UIMetaData_LMG_Medium_01", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/LMG_Medium_01/DA_UIMetaData_LMG_Medium_01_Stats", "DA_UIMetaData_LMG_Medium_01_Stats", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/Pistol_01/Ascended/DA_UIMetaData_Pistol_01_Ascended", "DA_UIMetaData_Pistol_01_Ascended", UiMetaDataError, null),
    ];
}
