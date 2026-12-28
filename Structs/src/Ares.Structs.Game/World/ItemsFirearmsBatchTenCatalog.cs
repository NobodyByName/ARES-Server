using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a firearm asset extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 10.
/// </summary>
public sealed record FirearmBatchTenPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked quality redirector definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 10. Unresolved import references and
/// absent fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchTenRedirectorDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    string? ActualItem,
    int? QualityLevel);

/// <summary>
/// Verified cooked item effect modifier entry in batch 10. Empty <c>Source</c> strings
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchTenItemEffectDefinition(
    string TextFormatNamespace,
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue,
    int EffectType);

/// <summary>
/// Verified cooked <c>UIGameplayItemMetaDataItem_*</c> inner export summary extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 10. Undecoded outer <c>UIMetaDataAsset</c>
/// exports, unresolved <c>PersistenceDataAsset</c> references, and absent/empty fields remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchTenUiMetaDataItemDefinition(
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
    ImmutableArray<FirearmBatchTenItemEffectDefinition> ItemEffectData);

/// <summary>
/// Verified cooked dispersion state settings extracted from
/// <c>DA_DispersionState_HandCannon_DoubleAction_Snubnose_01</c> in batch 10.
/// </summary>
public sealed record FirearmBatchTenDispersionStateDefinition(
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
    double VelocityDispersionMax,
    double VelocityDispersion,
    double VelocityDispersionRecovery,
    double DispersionPopMax,
    double PopRecoverySpeed);

/// <summary>
/// Verified cooked item skin slot definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 10. Unresolved import references remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchTenSkinSlotDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked recoil profile settings extracted from
/// <c>DA_RecoilProfile_HandCannon_DoubleAction_Snubnose_01</c> in batch 10. Absent fields
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchTenRecoilProfileDefinition(
    string PackagePath,
    string AssetName,
    int SampleCount,
    double RecoverySpeed,
    double RecoveryDelay,
    double LerpSpeed,
    double? AdsGainMultiplier,
    double? ProceduralSwingSpeed,
    ImmutableArray<double>? YawProceduralRange,
    ImmutableArray<double> PitchProceduralRange);

/// <summary>
/// Verified cooked weapon animation reload timing extracted from
/// <c>DA_WeaponAnimations_HandCannon_DoubleAction_Snubnose_01</c> in batch 10. Unresolved
/// object references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchTenWeaponAnimationDefinition(
    string PackagePath,
    string AssetName,
    string? GunUpPose,
    double ReloadBlendOutPoint,
    double ReloadActionTriggerTime,
    double? ReloadActionBlendTimes,
    ImmutableArray<double> PreferredSpeedScaleRange,
    int ReloadActionCount);

/// <summary>
/// Records an undecoded or errored export from <c>next-batch-items-firearms-10.json</c>
/// with its decoded payload explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchTenUndecodedExportDefinition(
    string PackagePath,
    string ExportName,
    string SchemaError,
    string? DecodedPayload);

/// <summary>
/// Verified firearm item definitions (batch 10) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 31 exports under <c>/Game/Pioneer/Items/Firearms/</c>
/// covering <c>BattleRifle_SemiAuto_Light_01</c>, <c>HandCannon_DoubleAction_Snubnose_01</c>,
/// and <c>HandCannon_SingleAction_01/Ascended</c> (28 <c>complete</c> exports and 3
/// errored/undecoded exports explicitly left <see langword="null"/>).
/// </summary>
public static class ItemsFirearmsBatchTenCatalog
{
    private const string FirearmsNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms";
    private const string FirearmsDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms";
    private const string AscendedNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms_Ascended.ST_ItemNames_Firearms_Ascended";
    private const string AscendedDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms_Ascended.ST_ItemDescriptions_Firearms_Ascended";
    private const string ModifiersNs = "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers";
    private const string HeavyAmmoIcon = "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy.T_UI_Ammo_Heavy";
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 10 extracted <c>DA_Persistence_*</c> definitions in batch 10.</summary>
    public static ImmutableArray<FirearmBatchTenPersistenceDefinition> PersistenceAssets { get; } = [
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/Qualities/DA_Persistence_BattleRifle_SemiAuto_Light_01_T3", "DA_Persistence_BattleRifle_SemiAuto_Light_01_T3", "Online.Item.Weapon.Firearm.BattleRifle.SemiAuto_Light_01.T3", 955405569),
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/DA_Persistence_HandCannon_DoubleAction_Snubnose_01", "DA_Persistence_HandCannon_DoubleAction_Snubnose_01", "Online.Item.Weapon.Firearm.HandCannon.DoubleAction_Snubnose_01", 2063369706),
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/DA_Persistence_ItemSkinSlot_HandCannonDoubleActionSnubnose01", "DA_Persistence_ItemSkinSlot_HandCannonDoubleActionSnubnose01", "Online.Item.ItemSkinSlot.HandCannonDoubleActionSnubnose01", -878539336),
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/Qualities/DA_Persistence_HandCannon_DoubleAction_Snubnose_01_T0", "DA_Persistence_HandCannon_DoubleAction_Snubnose_01_T0", "Online.Item.Weapon.Firearm.HandCannon.DoubleAction_Snubnose_01.T0", -396572827),
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/Qualities/DA_Persistence_HandCannon_DoubleAction_Snubnose_01_T1", "DA_Persistence_HandCannon_DoubleAction_Snubnose_01_T1", "Online.Item.Weapon.Firearm.HandCannon.DoubleAction_Snubnose_01.T1", -171972741),
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/Qualities/DA_Persistence_HandCannon_DoubleAction_Snubnose_01_T2", "DA_Persistence_HandCannon_DoubleAction_Snubnose_01_T2", "Online.Item.Weapon.Firearm.HandCannon.DoubleAction_Snubnose_01.T2", -798506121),
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/Qualities/DA_Persistence_HandCannon_DoubleAction_Snubnose_01_T3", "DA_Persistence_HandCannon_DoubleAction_Snubnose_01_T3", "Online.Item.Weapon.Firearm.HandCannon.DoubleAction_Snubnose_01.T3", -867333101),
        new("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/DA_Persistence_HandCannon_SingleAction_01_Ascended", "DA_Persistence_HandCannon_SingleAction_01_Ascended", "Online.Item.Weapon.Rifle.HandCannon_01.Ascended", -876778121),
        new("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Permutations/DA_Persistence_HandCannon_SingleAction_01_ProjectileSplitter", "DA_Persistence_HandCannon_SingleAction_01_ProjectileSplitter", "Online.Item.Weapon.Rifle.HandCannon_01.Ascended.ProjectileSplitter", -397545725),
        new("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/Permutations/DA_Persistence_HandCannon_SingleAction_01_XRounds", "DA_Persistence_HandCannon_SingleAction_01_XRounds", "Online.Item.Weapon.Rifle.HandCannon_01.Ascended.XRounds", -246046071),
    ];

    /// <summary>All 8 extracted <c>DA_Redirector_*</c> definitions in batch 10.</summary>
    public static ImmutableArray<FirearmBatchTenRedirectorDefinition> Redirectors { get; } = [
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/Qualities/DA_Redirector_BattleRifle_SemiAuto_Light_01_T0", "DA_Redirector_BattleRifle_SemiAuto_Light_01_T0", null, null, null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/Qualities/DA_Redirector_BattleRifle_SemiAuto_Light_01_T1", "DA_Redirector_BattleRifle_SemiAuto_Light_01_T1", null, null, 1),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/Qualities/DA_Redirector_BattleRifle_SemiAuto_Light_01_T2", "DA_Redirector_BattleRifle_SemiAuto_Light_01_T2", null, null, 2),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/Qualities/DA_Redirector_BattleRifle_SemiAuto_Light_01_T3", "DA_Redirector_BattleRifle_SemiAuto_Light_01_T3", null, null, 3),
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/Qualities/DA_Redirector_HandCannon_DoubleAction_Snubnose_01_T0", "DA_Redirector_HandCannon_DoubleAction_Snubnose_01_T0", null, null, null),
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/Qualities/DA_Redirector_HandCannon_DoubleAction_Snubnose_01_T1", "DA_Redirector_HandCannon_DoubleAction_Snubnose_01_T1", null, null, 1),
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/Qualities/DA_Redirector_HandCannon_DoubleAction_Snubnose_01_T2", "DA_Redirector_HandCannon_DoubleAction_Snubnose_01_T2", null, null, 2),
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/Qualities/DA_Redirector_HandCannon_DoubleAction_Snubnose_01_T3", "DA_Redirector_HandCannon_DoubleAction_Snubnose_01_T3", null, null, 3),
    ];

    /// <summary>All 6 extracted <c>UIGameplayItemMetaDataItem_*</c> inner exports in batch 10.</summary>
    public static ImmutableArray<FirearmBatchTenUiMetaDataItemDefinition> UiMetaDataItems { get; } = [
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/DA_UIMetaData_HandCannon_DoubleAction_Snubnose_01", "UIGameplayItemMetaDataItem_0", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_HANDCANNON_DOUBLEACTION_SNUBNOSE_01", null, FirearmsDescNs, "ID_ITEMDESC_HANDCANNON_DOUBLEACTION_SNUBNOSE_01", null, 2, null, ["UI.ItemClassification.Category.Firearm.HandCannon"], HeavyAmmoIcon, "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_T3.T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_T3", "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_BigIcon_T3.T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_BigIcon_T3", []),
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/DA_UIMetaData_HandCannon_DoubleAction_Snubnose_01", "UIGameplayItemMetaDataItem_1", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_HANDCANNON_DOUBLEACTION_SNUBNOSE_01", null, FirearmsDescNs, "ID_ITEMDESC_HANDCANNON_DOUBLEACTION_SNUBNOSE_01", null, 2, 1, ["UI.ItemClassification.Category.Firearm.HandCannon"], HeavyAmmoIcon, "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_T0.T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_T0", "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_BigIcon_T0.T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_BigIcon_T0", []),
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/DA_UIMetaData_HandCannon_DoubleAction_Snubnose_01", "UIGameplayItemMetaDataItem_2", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_HANDCANNON_DOUBLEACTION_SNUBNOSE_01", null, FirearmsDescNs, "ID_ITEMDESC_HANDCANNON_DOUBLEACTION_SNUBNOSE_01", null, 2, 2, ["UI.ItemClassification.Category.Firearm.HandCannon"], HeavyAmmoIcon, "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_T1.T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_T1", "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_BigIcon_T1.T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_BigIcon_T1", [new FirearmBatchTenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 14.7, 0), new FirearmBatchTenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_NEGATIVE", null, 6.25, 0), new FirearmBatchTenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIREDISPERSIONGAIN_POSITIVE", null, 8.1, 0)]),
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/DA_UIMetaData_HandCannon_DoubleAction_Snubnose_01", "UIGameplayItemMetaDataItem_3", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_HANDCANNON_DOUBLEACTION_SNUBNOSE_01", null, FirearmsDescNs, "ID_ITEMDESC_HANDCANNON_DOUBLEACTION_SNUBNOSE_01", null, 2, 3, ["UI.ItemClassification.Category.Firearm.HandCannon"], HeavyAmmoIcon, "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_T2.T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_T2", "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_BigIcon_T2.T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_BigIcon_T2", [new FirearmBatchTenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 29.4, 0), new FirearmBatchTenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_NEGATIVE", null, 12.5, 0), new FirearmBatchTenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIREDISPERSIONGAIN_POSITIVE", null, 16.2, 0)]),
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/DA_UIMetaData_HandCannon_DoubleAction_Snubnose_01", "UIGameplayItemMetaDataItem_4", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_HANDCANNON_DOUBLEACTION_SNUBNOSE_01", null, FirearmsDescNs, "ID_ITEMDESC_HANDCANNON_DOUBLEACTION_SNUBNOSE_01", null, 2, 4, ["UI.ItemClassification.Category.Firearm.HandCannon"], HeavyAmmoIcon, "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_T3.T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_T3", "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_BigIcon_T3.T_UI_Icon_HandCannon_DoubleAction_Snubnose_01_BigIcon_T3", [new FirearmBatchTenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 44.1, 0), new FirearmBatchTenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_NEGATIVE", null, 18.75, 0), new FirearmBatchTenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIREDISPERSIONGAIN_POSITIVE", null, 24, 0)]),
        new("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/DA_UIMetaData_HandCannon_SingleAction_01_Ascended", "UIGameplayItemMetaDataItem_20", null, null, AscendedNameNs, "ST_ITEMNAME_FIREARM_ASCENDED_HANDCANNON_SINGLEACTION_01", null, AscendedDescNs, "ID_ITEMDESC_ASCENDED_HANDCANNON_SINGLEACTION_01", null, 6, 5, ["UI.ItemClassification.Category.Firearm.HandCannon"], HeavyAmmoIcon, "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/T_UI_Icon_HandCannon_SingleAction_01_Ascended_T0.T_UI_Icon_HandCannon_SingleAction_01_Ascended_T0", "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/T_UI_Icon_HandCannon_SingleAction_01_Ascended_Big_T0.T_UI_Icon_HandCannon_SingleAction_01_Ascended_Big_T0", [new FirearmBatchTenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_POSITIVE", null, 18.75, 0), new FirearmBatchTenItemEffectDefinition(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 75, 0)]),
    ];

    /// <summary>All 1 extracted <c>DA_DispersionState_*</c> definitions in batch 10.</summary>
    public static ImmutableArray<FirearmBatchTenDispersionStateDefinition> DispersionStates { get; } = [
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/DA_DispersionState_HandCannon_DoubleAction_Snubnose_01", "DA_DispersionState_HandCannon_DoubleAction_Snubnose_01", 6, 7, 10, 0.15000000596046448, 3, 0.25, 1.2, 0.7, 4.5, 1.5, 6, 0.5, 1),
    ];

    /// <summary>All 1 extracted <c>DA_ItemSkinSlot_*</c> definitions in batch 10.</summary>
    public static ImmutableArray<FirearmBatchTenSkinSlotDefinition> SkinSlots { get; } = [
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/DA_ItemSkinSlot_HandCannonDoubleActionSnubnose01", "DA_ItemSkinSlot_HandCannonDoubleActionSnubnose01", null, ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.HandCannonDoubleActionSnubnose01", "Online.Release.2.0"], 2),
    ];

    /// <summary>All 1 extracted <c>DA_RecoilProfile_*</c> definitions in batch 10.</summary>
    public static ImmutableArray<FirearmBatchTenRecoilProfileDefinition> RecoilProfiles { get; } = [
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/DA_RecoilProfile_HandCannon_DoubleAction_Snubnose_01", "DA_RecoilProfile_HandCannon_DoubleAction_Snubnose_01", 8, 1.2, 0.4, 0.3, null, null, null, [1, 1]),
    ];

    /// <summary>All 1 extracted <c>DA_WeaponAnimations_*</c> definitions in batch 10.</summary>
    public static ImmutableArray<FirearmBatchTenWeaponAnimationDefinition> WeaponAnimations { get; } = [
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/DA_WeaponAnimations_HandCannon_DoubleAction_Snubnose_01", "DA_WeaponAnimations_HandCannon_DoubleAction_Snubnose_01", null, 2.1, 0.31, null, [1, 1], 4),
    ];

    /// <summary>All 3 undecoded/errored exports recorded explicitly as <see langword="null"/>.</summary>
    public static ImmutableArray<FirearmBatchTenUndecodedExportDefinition> UndecodedExports { get; } = [
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/DA_ItemAnimationContainer_HandCannon_DoubleAction_Snubnose_01", "DA_ItemAnimationContainer_HandCannon_DoubleAction_Snubnose_01", "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/DA_ItemAnimationContainer_HandCannon_DoubleAction_Snubnose_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 2214: Struct BWABlendSettings has no known layout", null),
        new("/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/DA_UIMetaData_HandCannon_DoubleAction_Snubnose_01", "DA_UIMetaData_HandCannon_DoubleAction_Snubnose_01", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Ascended/DA_UIMetaData_HandCannon_SingleAction_01_Ascended", "DA_UIMetaData_HandCannon_SingleAction_01_Ascended", UiMetaDataError, null),
    ];
}
