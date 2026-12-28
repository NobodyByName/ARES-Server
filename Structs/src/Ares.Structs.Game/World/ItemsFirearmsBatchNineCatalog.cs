using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked persistence data for a firearm asset extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 9.
/// </summary>
public sealed record FirearmBatchNinePersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked quality redirector definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Qualities/</c> in batch 9.
/// Unresolved import references and absent fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchNineRedirectorDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    string? ActualItem,
    int? QualityLevel);

/// <summary>
/// Verified cooked item effect modifier entry in batch 9. Empty <c>Source</c> strings
/// remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchNineItemEffectDefinition(
    string TextFormatNamespace,
    string TextFormatKey,
    string? TextFormatSource,
    double ModifierValue,
    int EffectType);

/// <summary>
/// Verified cooked <c>UIGameplayItemMetaDataItem_*</c> inner export summary extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 9. Undecoded outer <c>UIMetaDataAsset</c>
/// exports, unresolved <c>PersistenceDataAsset</c> references, and absent/empty fields remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchNineUiMetaDataItemDefinition(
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
    ImmutableArray<FirearmBatchNineItemEffectDefinition> ItemEffectData);

/// <summary>
/// Verified cooked floating-point stat export from
/// <c>DA_UIMetaData_BattleRifle_LeverAction_01_Stats</c> in batch 9.
/// </summary>
public sealed record FirearmBatchNineFloatingPointStatDefinition(
    string PackagePath,
    string ExportName,
    double StatValue,
    string DefaultFormatKey,
    int? CompareMode,
    string StatNameKey,
    int PropertyHash);

/// <summary>
/// Verified cooked progress-bar stat export from
/// <c>DA_UIMetaData_BattleRifle_LeverAction_01_Stats</c> in batch 9.
/// </summary>
public sealed record FirearmBatchNineProgressBarStatDefinition(
    string PackagePath,
    string ExportName,
    double StatValue,
    double StatMaximum,
    string StatNameKey,
    int PropertyHash);

/// <summary>
/// Verified cooked item skin slot definition extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 9. Unresolved import references remain
/// explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchNineSkinSlotDefinition(
    string PackagePath,
    string AssetName,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified cooked recoil profile settings extracted from
/// <c>/Game/Pioneer/Items/Firearms/</c> in batch 9. Absent fields remain explicitly
/// <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchNineRecoilProfileDefinition(
    string PackagePath,
    string AssetName,
    int SampleCount,
    double RecoverySpeed,
    double AdsGainMultiplier,
    double LerpSpeed,
    double? ProceduralSwingSpeed,
    ImmutableArray<double>? YawProceduralRange,
    ImmutableArray<double> PitchProceduralRange);

/// <summary>
/// Verified cooked weapon animation reload timing extracted from
/// <c>DA_WeaponAnimations_BattleRifle_SemiAuto_Light_01</c> in batch 9. Unresolved object
/// references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchNineWeaponAnimationDefinition(
    string PackagePath,
    string AssetName,
    string? GunUpPose,
    double ReloadBlendOutPoint,
    double ReloadActionTriggerTime,
    double ReloadActionBlendTimes,
    ImmutableArray<double> PreferredSpeedScaleRange,
    int ReloadActionCount);

/// <summary>
/// Records an undecoded or errored export from <c>next-batch-items-firearms-9.json</c>
/// with its decoded payload explicitly <see langword="null"/>.
/// </summary>
public sealed record FirearmBatchNineUndecodedExportDefinition(
    string PackagePath,
    string ExportName,
    string SchemaError,
    string? DecodedPayload);

/// <summary>
/// Verified firearm item definitions (batch 9) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 44 exports under <c>/Game/Pioneer/Items/Firearms/</c>
/// covering <c>BattleRifle_LeverAction_01</c> and <c>BattleRifle_SemiAuto_Light_01</c>
/// (38 <c>complete</c> exports and 6 errored/undecoded exports explicitly left
/// <see langword="null"/>).
/// </summary>
public static class ItemsFirearmsBatchNineCatalog
{
    private const string FirearmsNameNs = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms";
    private const string FirearmsDescNs = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms";
    private const string ModifiersNs = "/Game/Pioneer/UI/Localization/ST_ItemStats_Modifiers.ST_ItemStats_Modifiers";
    private const string MediumAmmoIcon = "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium";
    private const string LightAmmoIcon = "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light.T_UI_Ammo_Light";
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 11 extracted <c>DA_Persistence_*</c> definitions in batch 9.</summary>
    public static ImmutableArray<FirearmBatchNinePersistenceDefinition> PersistenceAssets { get; } = [
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_Persistence_BattleRifle_LeverAction_01", "DA_Persistence_BattleRifle_LeverAction_01", "Online.Item.Weapon.Rifle.BattleRifle_01", 1503794034),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_Persistence_ItemSkinSlot_BattleRifleLeverAction01", "DA_Persistence_ItemSkinSlot_BattleRifleLeverAction01", "Online.Item.ItemSkinSlot.BattleRifleLeverAction01", -836975388),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Qualities/DA_Persistence_BattleRifle_LeverAction_01_T0", "DA_Persistence_BattleRifle_LeverAction_01_T0", "Online.Item.Weapon.Rifle.BattleRifle_01.0", 1443595066),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Qualities/DA_Persistence_BattleRifle_LeverAction_01_T1", "DA_Persistence_BattleRifle_LeverAction_01_T1", "Online.Item.Weapon.Rifle.BattleRifle_01.1", -595215449),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Qualities/DA_Persistence_BattleRifle_LeverAction_01_T2", "DA_Persistence_BattleRifle_LeverAction_01_T2", "Online.Item.Weapon.Rifle.BattleRifle_01.2", -1520827186),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Qualities/DA_Persistence_BattleRifle_LeverAction_01_T3", "DA_Persistence_BattleRifle_LeverAction_01_T3", "Online.Item.Weapon.Rifle.BattleRifle_01.3", 1650182822),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/DA_Persistence_BattleRifle_SemiAuto_Light_01", "DA_Persistence_BattleRifle_SemiAuto_Light_01", "Online.Item.Weapon.Firearm.BattleRifle.SemiAuto_Light_01", 1937104159),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/DA_Persistence_ItemSkinSlot_BattleRifleSemiAutoLight01", "DA_Persistence_ItemSkinSlot_BattleRifleSemiAutoLight01", "Online.Item.ItemSkinSlot.BattleRifleSemiAutoLight01", 2001531087),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/Qualities/DA_Persistence_BattleRifle_SemiAuto_Light_01_T0", "DA_Persistence_BattleRifle_SemiAuto_Light_01_T0", "Online.Item.Weapon.Firearm.BattleRifle.SemiAuto_Light_01.T0", 1399905984),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/Qualities/DA_Persistence_BattleRifle_SemiAuto_Light_01_T1", "DA_Persistence_BattleRifle_SemiAuto_Light_01_T1", "Online.Item.Weapon.Firearm.BattleRifle.SemiAuto_Light_01.T1", 2026040918),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/Qualities/DA_Persistence_BattleRifle_SemiAuto_Light_01_T2", "DA_Persistence_BattleRifle_SemiAuto_Light_01_T2", "Online.Item.Weapon.Firearm.BattleRifle.SemiAuto_Light_01.T2", 1648351174),
    ];

    /// <summary>All 4 extracted <c>DA_Redirector_*</c> definitions in batch 9.</summary>
    public static ImmutableArray<FirearmBatchNineRedirectorDefinition> Redirectors { get; } = [
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Qualities/DA_Redirector_BattleRifle_LeverAction_01_T0", "DA_Redirector_BattleRifle_LeverAction_01_T0", null, null, null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Qualities/DA_Redirector_BattleRifle_LeverAction_01_T1", "DA_Redirector_BattleRifle_LeverAction_01_T1", null, null, 1),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Qualities/DA_Redirector_BattleRifle_LeverAction_01_T2", "DA_Redirector_BattleRifle_LeverAction_01_T2", null, null, 2),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Qualities/DA_Redirector_BattleRifle_LeverAction_01_T3", "DA_Redirector_BattleRifle_LeverAction_01_T3", null, null, 3),
    ];

    /// <summary>All 10 extracted <c>UIGameplayItemMetaDataItem_*</c> inner exports in batch 9.</summary>
    public static ImmutableArray<FirearmBatchNineUiMetaDataItemDefinition> UiMetaDataItems { get; } = [
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_UIMetaData_BattleRifle_LeverAction_01", "UIGameplayItemMetaDataItem_1", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_BATTLERIFLE_LEVERACTION_01", null, FirearmsDescNs, "ID_ITEMDESC_BATTLERIFLE_LEVERACTION_01", null, null, null, ["UI.ItemClassification.Category.Firearm.BattleRifle"], MediumAmmoIcon, "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/T_UI_Icon_BattleRifle_LeverAction_01_T3.T_UI_Icon_BattleRifle_LeverAction_01_T3", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/T_UI_Icon_BattleRifle_LeverAction_01_Big_A_T3.T_UI_Icon_BattleRifle_LeverAction_01_Big_A_T3", []),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_UIMetaData_BattleRifle_LeverAction_01", "UIGameplayItemMetaDataItem_2", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_BATTLERIFLE_LEVERACTION_01", null, FirearmsDescNs, "ID_ITEMDESC_BATTLERIFLE_LEVERACTION_01_SHORT", null, 3, 1, ["UI.ItemClassification.Category.Firearm.BattleRifle"], MediumAmmoIcon, "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/T_UI_Icon_BattleRifle_LeverAction_01_T0.T_UI_Icon_BattleRifle_LeverAction_01_T0", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/T_UI_Icon_BattleRifle_LeverAction_01_Big_A_T0.T_UI_Icon_BattleRifle_LeverAction_01_Big_A_T0", []),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_UIMetaData_BattleRifle_LeverAction_01", "UIGameplayItemMetaDataItem_7", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_BATTLERIFLE_LEVERACTION_01", null, FirearmsDescNs, "ID_ITEMDESC_BATTLERIFLE_LEVERACTION_01_SHORT", null, 3, 2, ["UI.ItemClassification.Category.Firearm.BattleRifle"], MediumAmmoIcon, "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/T_UI_Icon_BattleRifle_LeverAction_01_T1.T_UI_Icon_BattleRifle_LeverAction_01_T1", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/T_UI_Icon_BattleRifle_LeverAction_01_Big_A_T1.T_UI_Icon_BattleRifle_LeverAction_01_Big_A_T1", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_POSITIVE", null, 16.6, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 25, 0)]),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_UIMetaData_BattleRifle_LeverAction_01", "UIGameplayItemMetaDataItem_8", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_BATTLERIFLE_LEVERACTION_01", null, FirearmsDescNs, "ID_ITEMDESC_BATTLERIFLE_LEVERACTION_01_SHORT", null, 3, 3, ["UI.ItemClassification.Category.Firearm.BattleRifle"], MediumAmmoIcon, "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/T_UI_Icon_BattleRifle_LeverAction_01_T2.T_UI_Icon_BattleRifle_LeverAction_01_T2", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/T_UI_Icon_BattleRifle_LeverAction_01_Big_A_T2.T_UI_Icon_BattleRifle_LeverAction_01_Big_A_T2", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_POSITIVE", null, 33.3, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 50, 0)]),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_UIMetaData_BattleRifle_LeverAction_01", "UIGameplayItemMetaDataItem_9", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_BATTLERIFLE_LEVERACTION_01", null, FirearmsDescNs, "ID_ITEMDESC_BATTLERIFLE_LEVERACTION_01_SHORT", null, 3, 4, ["UI.ItemClassification.Category.Firearm.BattleRifle"], MediumAmmoIcon, "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/T_UI_Icon_BattleRifle_LeverAction_01_T3.T_UI_Icon_BattleRifle_LeverAction_01_T3", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/T_UI_Icon_BattleRifle_LeverAction_01_Big_A_T3.T_UI_Icon_BattleRifle_LeverAction_01_Big_A_T3", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_DISPERSIONRECOVERYTIME_POSITIVE", null, 50, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 75, 0)]),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/DA_UIMetaData_BattleRifle_SemiAuto_Light_01", "UIGameplayItemMetaDataItem_0", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_BATTLERIFLE_SEMIAUTO_LIGHT_01", null, FirearmsDescNs, "ID_ITEMDESC_BATTLERIFLE_SEMIAUTO_LIGHT_01", null, 2, null, ["UI.ItemClassification.Category.Firearm.BattleRifle"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/T_UI_Icon_BattleRifle_SemiAuto_Light_01_SmallIcon_T3.T_UI_Icon_BattleRifle_SemiAuto_Light_01_SmallIcon_T3", "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/T_UI_Icon_BattleRifle_SemiAuto_Light_01_BigIcon_T3.T_UI_Icon_BattleRifle_SemiAuto_Light_01_BigIcon_T3", []),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/DA_UIMetaData_BattleRifle_SemiAuto_Light_01", "UIGameplayItemMetaDataItem_1", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_BATTLERIFLE_SEMIAUTO_LIGHT_01", null, FirearmsDescNs, "ID_ITEMDESC_BATTLERIFLE_SEMIAUTO_LIGHT_01", null, 2, 1, ["UI.ItemClassification.Category.Firearm.BattleRifle"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/T_UI_Icon_BattleRifle_SemiAuto_Light_01_SmallIcon_T0.T_UI_Icon_BattleRifle_SemiAuto_Light_01_SmallIcon_T0", "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/T_UI_Icon_BattleRifle_SemiAuto_Light_01_BigIcon_T0.T_UI_Icon_BattleRifle_SemiAuto_Light_01_BigIcon_T0", []),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/DA_UIMetaData_BattleRifle_SemiAuto_Light_01", "UIGameplayItemMetaDataItem_2", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_BATTLERIFLE_SEMIAUTO_LIGHT_01", null, FirearmsDescNs, "ID_ITEMDESC_BATTLERIFLE_SEMIAUTO_LIGHT_01", null, 2, 2, ["UI.ItemClassification.Category.Firearm.BattleRifle"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/T_UI_Icon_BattleRifle_SemiAuto_Light_01_SmallIcon_T1.T_UI_Icon_BattleRifle_SemiAuto_Light_01_SmallIcon_T1", "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/T_UI_Icon_BattleRifle_SemiAuto_Light_01_BigIcon_T1.T_UI_Icon_BattleRifle_SemiAuto_Light_01_BigIcon_T1", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 10.5, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 8.6, 0)]),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/DA_UIMetaData_BattleRifle_SemiAuto_Light_01", "UIGameplayItemMetaDataItem_3", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_BATTLERIFLE_SEMIAUTO_LIGHT_01", null, FirearmsDescNs, "ID_ITEMDESC_BATTLERIFLE_SEMIAUTO_LIGHT_01", null, 2, 3, ["UI.ItemClassification.Category.Firearm.BattleRifle"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/T_UI_Icon_BattleRifle_SemiAuto_Light_01_SmallIcon_T2.T_UI_Icon_BattleRifle_SemiAuto_Light_01_SmallIcon_T2", "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/T_UI_Icon_BattleRifle_SemiAuto_Light_01_BigIcon_T2.T_UI_Icon_BattleRifle_SemiAuto_Light_01_BigIcon_T2", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 21, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 17.5, 0)]),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/DA_UIMetaData_BattleRifle_SemiAuto_Light_01", "UIGameplayItemMetaDataItem_4", null, null, FirearmsNameNs, "ST_ITEMNAME_FIREARM_BATTLERIFLE_SEMIAUTO_LIGHT_01", null, FirearmsDescNs, "ID_ITEMDESC_BATTLERIFLE_SEMIAUTO_LIGHT_01", null, 2, 4, ["UI.ItemClassification.Category.Firearm.BattleRifle"], LightAmmoIcon, "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/T_UI_Icon_BattleRifle_SemiAuto_Light_01_SmallIcon_T3.T_UI_Icon_BattleRifle_SemiAuto_Light_01_SmallIcon_T3", "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/T_UI_Icon_BattleRifle_SemiAuto_Light_01_BigIcon_T3.T_UI_Icon_BattleRifle_SemiAuto_Light_01_BigIcon_T3", [new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_RELOADSPEED_POSITIVE", null, 31.6, 0), new(ModifiersNs, "ID_ITEMSTATS_MODIFIERS_FIRERATE_POSITIVE", null, 25.7, 0)]),
    ];

    /// <summary>All 2 decoded <c>UIFloatingPointStat_*</c> exports in batch 9.</summary>
    public static ImmutableArray<FirearmBatchNineFloatingPointStatDefinition> FloatingPointStats { get; } = [
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_UIMetaData_BattleRifle_LeverAction_01_Stats", "UIFloatingPointStat_1", 3, "ID_STATS_FORMAT_TIME", 1, "ID_STATS_RELOAD_TIME", 357935440),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_UIMetaData_BattleRifle_LeverAction_01_Stats", "UIFloatingPointStat_2", 1000, "ID_STATS_FORMAT_RPM", null, "ID_STATS_FIRE_RATE", 1553116747),
    ];

    /// <summary>All 3 decoded <c>UIProgressBarStat_*</c> exports in batch 9.</summary>
    public static ImmutableArray<FirearmBatchNineProgressBarStatDefinition> ProgressBarStats { get; } = [
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_UIMetaData_BattleRifle_LeverAction_01_Stats", "UIProgressBarStat_1", 5000.9765625, 20000, "ID_STATS_DAMAGE_RANGE", 7023609),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_UIMetaData_BattleRifle_LeverAction_01_Stats", "UIProgressBarStat_2", 4.492404937744141, 5, "ID_STATS_HANDLING", 1039726891),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_UIMetaData_BattleRifle_LeverAction_01_Stats", "UIProgressBarStat_3", 9.289999961853027, 10, "ID_STATS_ACCURACY", 1601760706),
    ];

    /// <summary>All 2 extracted <c>DA_ItemSkinSlot_*</c> definitions in batch 9.</summary>
    public static ImmutableArray<FirearmBatchNineSkinSlotDefinition> SkinSlots { get; } = [
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_ItemSkinSlot_BattleRifleLeverAction01", "DA_ItemSkinSlot_BattleRifleLeverAction01", null, ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.BattleRifleLeverAction01", "Online.Release.2.0"], 2),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/DA_ItemSkinSlot_BattleRifleSemiAutoLight01", "DA_ItemSkinSlot_BattleRifleSemiAutoLight01", null, ["ItemSkin.ItemType.Slot", "ItemSkin.SkinnableItem.BattleRifleSemiAutoLight01", "Online.Release.2.0"], 2),
    ];

    /// <summary>All 2 extracted <c>DA_RecoilProfile_*</c> definitions in batch 9.</summary>
    public static ImmutableArray<FirearmBatchNineRecoilProfileDefinition> RecoilProfiles { get; } = [
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_RecoilProfile_BattleRifle_LeverAction_01", "DA_RecoilProfile_BattleRifle_LeverAction_01", 8, 3.5, 0.699999988079071, 0.4, null, null, [1, 1]),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/DA_RecoilProfile_BattleRifle_SemiAuto_Light_01", "DA_RecoilProfile_BattleRifle_SemiAuto_Light_01", 8, 0.2, 0.7, 0.18, null, null, [0, 1]),
    ];

    /// <summary>All 1 extracted <c>DA_WeaponAnimations_*</c> definitions in batch 9.</summary>
    public static ImmutableArray<FirearmBatchNineWeaponAnimationDefinition> WeaponAnimations { get; } = [
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/DA_WeaponAnimations_BattleRifle_SemiAuto_Light_01", "DA_WeaponAnimations_BattleRifle_SemiAuto_Light_01", null, 2.6, 0.36, 0.25, [1, 1], 3),
    ];

    /// <summary>All 6 undecoded/errored exports recorded explicitly as <see langword="null"/>.</summary>
    public static ImmutableArray<FirearmBatchNineUndecodedExportDefinition> UndecodedExports { get; } = [
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_UIMetaData_BattleRifle_LeverAction_01", "DA_UIMetaData_BattleRifle_LeverAction_01", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_UIMetaData_BattleRifle_LeverAction_01_Stats", "UIFloatingPointStat_0", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_UIMetaData_BattleRifle_LeverAction_01_Stats: UIFloatingPointStat.AttirbuteOverride at offset 2286: String length 1331734580 at offset 2342 is too large", null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_UIMetaData_BattleRifle_LeverAction_01_Stats", "DA_UIMetaData_BattleRifle_LeverAction_01_Stats", UiMetaDataError, null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_UIMetaData_BattleRifle_LeverAction_01_Stats", "UIProgressBarStat_0", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/DA_UIMetaData_BattleRifle_LeverAction_01_Stats: UIProgressBarStat.Modifiers at offset 2602: Count -1934671434 at offset 2661 is outside 0..1048576", null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/DA_ItemAnimationContainer_BattleRifle_SemiAuto_Light_01", "DA_ItemAnimationContainer_BattleRifle_SemiAuto_Light_01", "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/DA_ItemAnimationContainer_BattleRifle_SemiAuto_Light_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 1768: Struct BWABlendSettings has no known layout", null),
        new("/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/DA_UIMetaData_BattleRifle_SemiAuto_Light_01", "DA_UIMetaData_BattleRifle_SemiAuto_Light_01", UiMetaDataError, null),
    ];
}
